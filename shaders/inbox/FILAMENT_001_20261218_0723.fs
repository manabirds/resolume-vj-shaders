/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFbm(vec2 p, vec2 cT) {
    float sum = 0.0;
    float amp = 1.0;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; i++) {
        float n = 1.0 - abs(noise(p + cT) * 2.0 - 1.0);
        sum += n * amp;
        p = rot * p * 2.02;
        amp *= 0.5;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 cT = vec2(cos(t), sin(t)) * 1.5;

    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float sector = 6.2831853 / floor(uSymmetry);
    a = mod(a, sector) - sector * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;

    float f = ridgedFbm(p, cT);
    float fWarp = ridgedFbm(p + vec2(f, -f) * 0.8, cT * 1.3);

    float plasma = pow(clamp(fWarp * 0.5, 0.0, 1.0), uTightness);
    plasma *= smoothstep(0.05, 0.2, r) * smoothstep(1.8, 0.3, r);

    float audioBoost = 1.0 + pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5) * 3.0;
    plasma *= audioBoost;

    vec3 colA = vec3(0.1, 0.5, 1.0);
    vec3 colB = vec3(0.9, 0.2, 1.0);
    vec3 col = mix(colA, colB, sin(r * 8.0 - t * 4.0) * 0.5 + 0.5) * plasma * 2.5;
    col += vec3(0.8, 0.9, 1.0) * pow(plasma, 2.0) * 2.0;

    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.03, 0.1, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
