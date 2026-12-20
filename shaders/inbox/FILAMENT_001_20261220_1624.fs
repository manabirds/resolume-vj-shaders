/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Plasma Arc Filaments",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TWO_PI = 6.28318530718;

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float vnoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; i++) {
        v += a * vnoise(p);
        p = rot * p * 2.02;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
    vec2 loopVec = vec2(cos(loopT), sin(loopT));

    float angle = atan(uv.y, uv.x);
    float r = length(uv);
    float seg = TWO_PI / uSymmetry;
    angle = abs(mod(angle + seg * 0.5, seg) - seg * 0.5);
    vec2 p = vec2(cos(angle), sin(angle)) * r * uScale;

    vec2 q = vec2(fbm(p + loopVec * 0.8), fbm(p + vec2(5.2, 1.3) + loopVec * 0.5));
    float n = fbm(p + 3.0 * q);
    float ridge = 1.0 - abs(n * 2.0 - 1.0);
    float arc = pow(ridge, uTightness) * (1.0 + 3.0 * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

    vec3 col = mix(vec3(0.05, 0.4, 1.0), vec3(0.0, 0.95, 0.9), q.x);
    col = mix(col, vec3(1.0, 0.3, 0.9), q.y * 0.8);
    col = col * arc * 3.5 + vec3(1.0) * pow(arc, 2.5) * 4.0;

    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
