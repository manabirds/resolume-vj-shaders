/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Flowing sheets of iridescent silk and opal marble fold into one another through multi-stage domain warping, catching pearlescent highlights along smooth ridges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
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
    mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
    for (int i = 0; i < 4; ++i) {
        v += a * noise(p);
        p = rot * p * 2.0;
        a *= 0.5;
    }
    return v;
}
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.3, 8.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.8;
    vec2 p = uv * uScale;
    vec2 flow = vec2(cos(t * 0.785), sin(t * 0.785));
    vec2 q = vec2(fbm(p + flow), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + uWarpDepth * q + flow * 0.5), fbm(p + uWarpDepth * q - flow * 0.5));
    float f = fbm(p + r);
    vec3 col = cosinePalette(f * 2.0 + length(q) * 0.5, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    float sheen = pow(abs(f * 2.0 - 1.0), 1.5) * uSheen * (1.0 + audioBoost);
    col += vec3(sheen);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
