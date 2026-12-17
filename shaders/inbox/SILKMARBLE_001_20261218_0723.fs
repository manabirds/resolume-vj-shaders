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
    float val = 0.0;
    float amp = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; i++) {
        val += amp * noise(p);
        p = rot * p * 2.05;
        amp *= 0.5;
    }
    return val;
}

vec3 palette(float d) {
    return vec3(0.5, 0.5, 0.5) + vec3(0.5, 0.5, 0.5) * cos(6.28318 * (vec3(1.0, 1.0, 1.0) * d + vec3(0.1, 0.33, 0.67)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 motion = vec2(cos(t), sin(t)) * 0.8;

    vec2 p = uv * uScale;
    vec2 q = vec2(fbm(p + motion), fbm(p + vec2(5.2, 1.3) - motion));
    vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + motion * 0.5),
                  fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - motion * 0.5));
    float f = fbm(p + r * 1.4);

    vec3 col = palette(f + length(q) * 0.4 + length(r) * 0.3);

    vec2 eps = vec2(0.01, 0.0);
    float fx = (fbm(p + eps.xy + r) - f) / eps.x;
    float fy = (fbm(p + eps.yx + r) - f) / eps.x;
    vec3 normal = normalize(vec3(-fx, -fy, 1.0));
    vec3 light = normalize(vec3(cos(t), sin(t), 1.2));
    float spec = pow(max(0.0, dot(normal, light)), 12.0) * uSheen;
    col += vec3(0.9, 0.95, 1.0) * spec;

    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    col += col * kick * 0.6;

    gl_FragColor = vec4(col, 1.0);
}
