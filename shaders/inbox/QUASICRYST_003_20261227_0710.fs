/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference mesh and glowing diffraction lattice nodes with 2.5D analytical normals and orbiting speculars.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRimLight", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float t8 = TIME * (6.28318530718 / 8.0);
    float breath = 1.0 + 0.12 * sin(t8) - bass * 0.18;
    vec2 q = uv * uScale * breath;

    const int N_WAVES = 6;
    float sumW = 0.0;
    float ridgeAccum = 0.0;
    vec2 gradW = vec2(0.0);

    for (int i = 0; i < N_WAVES; i++) {
        float ang = float(i) * (3.14159265359 / 6.0);
        vec2 k = vec2(cos(ang), sin(ang));
        float parity = (mod(float(i), 2.0) < 0.5) ? 1.0 : -1.0;
        float phason = t8 * parity + uPhasonShift * float(i) * 0.52 + mid * 1.45 * parity;
        float arg = dot(q, k) + phason + TIME * uSpeed * 0.35 * parity;

        float w = cos(arg);
        sumW += w;
        gradW += -sin(arg) * k;

        float fw = max(fwidth(w), 1e-4);
        float line = 1.0 - smoothstep(0.0, 1.85 * fw, abs(w));
        float softHalo = exp(-abs(w) * 7.5) * 0.28;
        ridgeAccum += line + softHalo;
    }

    vec3 N = normalize(vec3(-gradW * 0.24, 1.0));
    float lAng = t8 + TIME * uSpeed * 0.3;
    vec3 lightPos = vec3(cos(lAng) * 1.45, sin(lAng) * 1.45, 1.25);
    vec3 L = normalize(lightPos - vec3(uv, 0.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 38.0);
    float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0) * uRimLight;

    float peakNorm = clamp(sumW / 6.0, 0.0, 1.0);
    float nodes = pow(peakNorm, 5.0) * uNodeGain * (1.0 + high * 1.85);
    float meshMask = clamp(ridgeAccum * 0.36, 0.0, 1.4);

    vec3 meshCol = mix(vec3(0.06, 0.48, 0.92), vec3(0.22, 0.96, 0.86), clamp(peakNorm * 1.35, 0.0, 1.0));
    vec3 col = meshCol * meshMask * uGlow * (0.45 + 0.75 * diff);
    col += vec3(0.62, 0.42, 1.0) * (spec * 0.9 + fresnel * 0.5) * clamp(meshMask + nodes, 0.0, 1.0);
    col += vec3(1.0, 0.90, 0.65) * nodes;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
