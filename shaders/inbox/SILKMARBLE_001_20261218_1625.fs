/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(17.1, 311.7))) * 43758.5453); }

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 r = mat2(0.8, -0.6, 0.6, 0.8);
    for (int i = 0; i < 5; i++) {
        v += a * noise(p);
        p = r * p * 2.02;
        a *= 0.5;
    }
    return v;
}

vec3 opalPalette(float t) {
    vec3 a = vec3(0.12, 0.1, 0.22);
    vec3 b = vec3(0.55, 0.45, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67);
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 loopTime = vec2(cos(t), sin(t));

    vec2 p = uv * uScale;
    vec2 q = vec2(fbm(p + loopTime * 0.4), fbm(p + vec2(5.2, 1.3) + loopTime * 0.3));
    vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + loopTime * 0.5),
                  fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - loopTime * 0.4));
    float f = fbm(p + r);

    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = opalPalette(f + length(q) * 0.4 + length(r) * 0.3);

    float sheen = pow(clamp(1.0 - length(r - q), 0.0, 1.0), 4.0) * uSheen;
    col += vec3(0.9, 0.85, 1.0) * sheen * (1.0 + audio * 1.5);
    col += vec3(0.2, 0.8, 0.9) * f * (0.6 + audio * 0.8);

    gl_FragColor = vec4(col, 1.0);
}
