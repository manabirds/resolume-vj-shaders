/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic Standing Wave Strings",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));

    float xNorm = clamp(uv.x + 0.5, 0.0, 1.0);
    vec3 accumCol = vec3(0.0);

    float bassB = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 3.0;
    float midB = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 3.0;
    float highB = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 3.0;

    for (int i = 0; i < 16; i++) {
        if (float(i) < uStrings) {
            float idx = float(i);
            float baseFreq = idx + 1.0;
            float mode = mod(baseFreq, uHarmonics) + 1.0;
            float yBase = (idx - (uStrings - 1.0) * 0.5) * 0.075;

            float standing = sin(3.14159265 * mode * xNorm) * sin(t * (1.5 + mode * 0.3) + idx * 0.785);
            float audioMult = 1.0;
            if (idx < 4.0) audioMult += bassB;
            else if (idx < 9.0) audioMult += midB;
            else audioMult += highB;

            float yWave = yBase + standing * uAmplitude * audioMult;
            float dist = abs(uv.y - yWave);

            float core = smoothstep(0.003, 0.0, dist);
            float glow = 0.005 / max(dist, 0.001);

            vec3 cyan = vec3(0.0, 0.85, 1.0);
            vec3 violet = vec3(0.7, 0.2, 1.0);
            vec3 strCol = mix(cyan, violet, sin(idx * 0.5 + hueShift * 6.28) * 0.5 + 0.5);

            accumCol += core * vec3(1.0) * 1.5 + (core * 0.5 + glow * 0.8) * strCol;
        }
    }

    float luma = max(accumCol.r, max(accumCol.g, accumCol.b));
    accumCol *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(accumCol.r, max(accumCol.g, accumCol.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(accumCol, alpha);
}
