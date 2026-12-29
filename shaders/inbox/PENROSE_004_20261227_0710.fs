/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] 5-fold aperiodic Penrose quasicrystal obsidian relief with 2.5D analytical SDF normals, orbiting 3D point light, Fresnel rims, and champagne gold seams.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float shapedFft(float v, float pwr) {
    return pow(clamp(v, 0.0, 1.0), pwr) * uAudioGain;
}

vec3 acesApprox(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

vec3 penroseWaves(vec2 p, float phaseShift) {
    float field = 0.0;
    vec2 grad = vec2(0.0);
    const int FOLDS = 5;
    for (int k = 0; k < FOLDS; k++) {
        float ang = 1.25663706 * float(k);
        vec2 dir = vec2(cos(ang), sin(ang));
        float arg = dot(p, dir) + phaseShift * cos(float(k) * 1.6180339);
        field += cos(arg);
        grad -= sin(arg) * dir;
    }
    return vec3(field / 5.0, grad / 5.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = shapedFft(audioBass, 2.5);
    float med = shapedFft(audioMed, 2.2);
    float high = shapedFft(audioHigh, 2.5);

    vec2 p = rot2(0.14 * sin(loopT) + 0.15 * med) * uv * (uScale * (1.0 + 0.08 * bass));
    vec3 w = penroseWaves(p, loopT * 2.0 + med * 1.5);

    float h = w.x;
    vec3 N = normalize(vec3(-w.yz * 1.85, 1.0));
    vec3 V = normalize(vec3(-uv * 0.35, 1.0));
    vec3 lightPos = vec3(cos(loopT * 2.0) * 1.15, sin(loopT * 2.0) * 0.95, 1.35);
    vec3 L = normalize(lightPos - vec3(uv, h * 0.15));
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 48.0);
    float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.2);

    float aa = max(fwidth(h), 0.002);
    float seamPrimary = smoothstep(0.08 + aa, 0.0, abs(h));
    float seamPhi = smoothstep(0.05 + aa, 0.0, abs(abs(h) - 0.381966));

    vec3 obsidian = vec3(0.0196, 0.0274, 0.0706);
    vec3 cyan = vec3(0.0235, 0.7137, 0.8314);
    vec3 indigo = vec3(0.3098, 0.2745, 0.8980);
    vec3 gold = vec3(0.9608, 0.7686, 0.4118);

    vec3 surface = obsidian * (0.65 + 0.85 * diff) + indigo * fresnel * (0.55 + 0.45 * high);
    surface += mix(cyan, gold, 0.35 + 0.65 * uGoldMix) * spec * (0.8 + 0.7 * bass);

    vec3 seamCol = mix(cyan, gold, uGoldMix * (0.5 + 0.5 * sin(h * 12.0 + loopT)));
    vec3 glowLines = seamCol * seamPrimary * (1.25 + 1.1 * bass) + indigo * seamPhi * 0.85;
    vec3 col = surface + glowLines * (0.6 + 0.9 * uGlow);

    col = acesApprox(col) * 1.85;
    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
