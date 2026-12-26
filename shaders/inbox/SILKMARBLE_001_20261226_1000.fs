/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Flowing silk and opal marble textures fill the full frame for Layer 4 via two-stage domain warping with iridescent pearlescent luster.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 5; i++) {
        v += a * noise(p);
        p = rot * p * 2.02;
        a *= 0.5;
    }
    return v;
}

vec3 palette(float t) {
    vec3 a = vec3(0.12, 0.10, 0.22);
    vec3 b = vec3(0.55, 0.45, 0.58);
    vec3 c = vec3(1.0, 1.0, 1.2);
    vec3 d = vec3(0.05, 0.33, 0.67);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;

    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t)) * 0.8;

    // Two-stage domain warping
    vec2 q = vec2(fbm(uv + tCirc), fbm(uv + vec2(5.2, 1.3) - tCirc));
    vec2 r = vec2(fbm(uv + uWarpDepth * q + vec2(1.7, 9.2) + 0.15 * tCirc),
                  fbm(uv + uWarpDepth * q + vec2(8.3, 2.8) - 0.15 * tCirc));
    float f = fbm(uv + uWarpDepth * r);

    // Rich iridescent silk palette mapping
    float colorParam = f * 0.6 + length(q) * 0.25 + length(r) * 0.35;
    vec3 col = palette(colorParam);

    // Pseudo-specular gradient sheen
    vec2 eps = vec2(0.005, 0.0);
    float fX = fbm(uv + eps.xy + uWarpDepth * r);
    float fY = fbm(uv + eps.yx + uWarpDepth * r);
    vec3 n = normalize(vec3(fX - f, fY - f, 0.015));
    vec3 l = normalize(vec3(cos(t), sin(t), 0.6));
    float spec = pow(max(0.0, dot(reflect(-l, n), vec3(0.0, 0.0, 1.0))), 16.0);

    col += vec3(0.85, 0.95, 1.0) * spec * uSheen * (1.0 + kick * 1.8);
    col += vec3(0.3, 0.1, 0.4) * length(q) * 0.5;
    col = col / (1.0 + col * 0.6);

    gl_FragColor = vec4(col, 1.0);
}
