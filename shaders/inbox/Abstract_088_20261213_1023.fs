/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "plasmaFrequency", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.4;

    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a += swirlTwist * r - t * 0.5;

    vec2 warpedUV = vec2(cos(a), sin(a)) * r;
    vec2 tCirc = vec2(cos(t), sin(t)) * 0.6;

    float v1 = sin(warpedUV.x * plasmaFrequency + tCirc.x * 2.0);
    float v2 = sin(warpedUV.y * plasmaFrequency + tCirc.y * 2.0);
    float v3 = sin((warpedUV.x + warpedUV.y) * plasmaFrequency * 0.8 + tCirc.x + tCirc.y);
    float v4 = sin(length(warpedUV + tCirc * 0.5) * (plasmaFrequency * 1.5) - t);

    float p = (v1 + v2 + v3 + v4) * 0.25;
    float pEdge = abs(dFdx(p)) + abs(dFdy(p));

    vec3 colA = 0.5 + 0.5 * cos(hueShift * 6.2831853 + p * 3.14159265 + vec3(0.0, 1.2, 2.4));
    vec3 colB = 0.5 + 0.5 * sin(hueShift * 6.2831853 + p * 4.0 + vec3(3.0, 1.0, 0.0));
    vec3 col = mix(colA, colB, 0.5 + 0.5 * sin(p * 5.0 + t));

    col = pow(col, vec3(1.0 / colorSaturation));
    col += pEdge * 3.5 * vec3(0.8, 1.0, 1.0);
    col *= glowIntensity * (1.0 + beat * 0.5);

    float vignette = smoothstep(1.3, 0.2, r);
    col *= vignette;
    col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);

    gl_FragColor = vec4(col, 1.0);
}
