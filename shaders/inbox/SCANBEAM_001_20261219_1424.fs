/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float aud = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    int beams = int(clamp(uBeamCount, 1.0, 16.0));

    for (int i = 0; i < 16; i++) {
        if (i >= beams) break;
        float fi = float(i) / float(beams);
        float angle = sin(loopT + fi * 6.2831853) * uSpread + (fi - 0.5) * 1.8;
        float ca = cos(angle);
        float sa = sin(angle);
        vec2 rotUV = vec2(ca * uv.x - sa * uv.y, sa * uv.x + ca * uv.y);
        
        float shift = sin(loopT * 2.0 + fi * 3.14159) * 0.3;
        float d = abs(rotUV.x - shift);
        float beam = exp(-d * uSharpness) * (1.0 + aud * 1.2);
        float core = exp(-d * (uSharpness * 3.5)) * 1.5;

        vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.6), fi);
        col += (beamCol * beam + vec3(1.0) * core) * exp(-abs(rotUV.y) * 0.8);
    }

    // ACES tonemapping to soften hot intersections
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float maxC = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.07, maxC);

    float alpha = uAlphaMode ? clamp(maxC * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
