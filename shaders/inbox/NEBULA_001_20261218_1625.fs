/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash12(i + vec2(0.0, 0.0)), hash12(i + vec2(1.0, 0.0)), u.x),
               mix(hash12(i + vec2(0.0, 1.0)), hash12(i + vec2(1.0, 1.0)), u.x), u.y);
}

mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 m = rot(0.55);
    for (int i = 0; i < 5; i++) {
        v += a * noise(p);
        p = m * p * 2.05;
        a *= 0.5;
    }
    return v;
}

vec3 palette(float t) {
    vec3 a = vec3(0.05, 0.02, 0.12);
    vec3 b = vec3(0.45, 0.35, 0.55);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.1, 0.35, 0.65);
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 loopTime = vec2(cos(t), sin(t)) * 0.6;

    vec2 p = uv * uScale + loopTime;
    float baseGas = fbm(p * 1.1) * uDensity;
    float ridge = pow(1.0 - abs(noise(p * 2.5 + baseGas) * 2.0 - 1.0), 3.0);

    float stars = 0.0;
    vec2 starUV = uv * 35.0;
    vec2 gId = floor(starUV);
    float r = hash12(gId);
    if (r > 0.96) {
        vec2 f = fract(starUV) - 0.5;
        stars = smoothstep(0.08, 0.0, length(f)) * hash12(gId + 1.2) * uStarfield;
    }

    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float density = baseGas + ridge * (0.8 + audio * 1.5);
    vec3 col = palette(density * 0.5 + t * 0.1) * density;
    col += vec3(0.9, 0.85, 1.0) * stars;
    col += vec3(0.2, 0.6, 1.0) * pow(ridge, 2.0) * (0.5 + audio * 1.2);

    gl_FragColor = vec4(col, 1.0);
}
