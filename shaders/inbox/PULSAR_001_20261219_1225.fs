/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    float wave = sin(r * uRingFreq - t * 4.0);
    float rings = pow(max(wave, 0.0), 8.0) * exp(-r * 2.8);

    float rot = t * 1.5;
    float beams = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness);
    beams *= exp(-r * 1.8);

    float core = 0.003 / (r * r + 0.002);
    float coreFlash = core * (1.0 + kick * 3.0);

    vec3 colRings = mix(vec3(0.0, 0.8, 1.0), vec3(0.3, 0.95, 1.0), sin(t) * 0.5 + 0.5);
    vec3 colBeams = mix(vec3(0.7, 0.3, 1.0), vec3(1.0, 1.0, 1.0), beams);
    vec3 colCore = vec3(0.9, 0.95, 1.0);

    vec3 col = colRings * rings * (1.5 + kick * 2.0);
    col += colBeams * beams * 2.0;
    col += colCore * coreFlash;

    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
