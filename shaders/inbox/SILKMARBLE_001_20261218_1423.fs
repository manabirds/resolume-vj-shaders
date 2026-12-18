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
mat2 rot2(float a) { float s = sin(a), c = cos(a); return mat2(c, -s, s, c); }

float hash2D(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }

float vnoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash2D(i), hash2D(i + vec2(1.0, 0.0)), f.x),
               mix(hash2D(i + vec2(0.0, 1.0)), hash2D(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0, a = 0.5;
    mat2 m = rot2(0.8);
    for(int i = 0; i < 4; i++) {
        v += a * vnoise(p);
        p = m * p * 2.05;
        a *= 0.5;
    }
    return v;
}

vec3 pal(float t) {
    vec3 a = vec3(0.15, 0.12, 0.25);
    vec3 b = vec3(0.55, 0.40, 0.50);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.35, 0.65);
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t)) * 0.7;

    vec2 p = uv * uScale;
    vec2 q = vec2(fbm(p + tCirc), fbm(p + vec2(5.2, 1.3) - tCirc));
    vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + tCirc), fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - tCirc));
    float f = fbm(p + r);

    vec3 col = pal(f + length(q) * 0.35 + length(r) * 0.25);

    vec2 eps = vec2(0.01, 0.0);
    float gradX = fbm(p + eps.xy + r) - fbm(p - eps.xy + r);
    float gradY = fbm(p + eps.yx + r) - fbm(p - eps.yx + r);
    vec2 sheenNorm = normalize(vec2(gradX, gradY) + 0.001);
    float sheen = pow(clamp(dot(sheenNorm, normalize(vec2(1.0, 1.0))), 0.0, 1.0), 4.0) * uSheen;

    float bassSurge = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5) * 1.5;
    col += vec3(1.0, 0.85, 0.95) * sheen;
    col *= (1.0 + bassSurge);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
