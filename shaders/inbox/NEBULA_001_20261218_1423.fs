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
mat2 rot2(float a) { float s = sin(a), c = cos(a); return mat2(c, -s, s, c); }

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p, vec2 tCirc) {
    float v = 0.0, a = 0.5;
    mat2 m = rot2(0.55);
    for(int i = 0; i < 4; i++) {
        v += a * noise(p + tCirc);
        p = m * p * 2.02;
        a *= 0.5;
    }
    return v;
}

vec3 pal(float t) {
    vec3 a = vec3(0.05, 0.02, 0.15);
    vec3 b = vec3(0.45, 0.35, 0.55);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.00, 0.33, 0.67);
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float cycle = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(cycle), sin(cycle)) * 0.8;

    vec2 p = uv * uScale;
    float baseGas = fbm(p, tCirc) * uDensity;
    float ridgeN = fbm(p * 1.5 + vec2(1.7, -0.8), -tCirc * 1.2);
    float filament = pow(1.0 - abs(ridgeN * 2.0 - 1.0), 3.0);

    vec2 starGrid = floor(uv * 70.0);
    float starR = hash21(starGrid);
    float starF = fract(uv * 70.0).x - 0.5;
    float star = (starR > 0.985) ? pow(1.0 - abs(starF) * 2.0, 8.0) * uStarfield : 0.0;

    float audioCore = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5) * 1.6;
    float densityMap = clamp(baseGas + filament * 0.9, 0.0, 2.0);
    vec3 col = pal(densityMap * 0.45 + filament * 0.2);
    col += vec3(0.0, 0.8, 1.0) * filament * 0.7;
    col += vec3(1.0, 0.9, 0.7) * (filament * filament + star);
    col *= (1.0 + audioCore);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
