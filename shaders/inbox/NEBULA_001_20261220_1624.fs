/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep Space Ionized Gas Filament Nebula",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
        p = rot * p * 2.04;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
    vec2 tCirc = vec2(cos(loopT), sin(loopT)) * 0.4;

    vec2 p = uv * uScale + tCirc;
    float baseGas = fbm(p) * uDensity;
    float filament = pow(1.0 - abs(fbm(p * 1.8 + vec2(2.1, 4.3)) * 2.0 - 1.0), 3.0);
    float bassBoost = 1.0 + 2.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec3 colA = vec3(0.05, 0.08, 0.35); // Deep Indigo
    vec3 colB = vec3(0.55, 0.1, 0.7);  // Royal Violet
    vec3 colC = vec3(0.0, 0.85, 0.95);  // Electric Cyan
    vec3 colD = vec3(1.0, 0.7, 0.25);  // Warm Gold

    vec3 nebula = mix(colA, colB, baseGas);
    nebula = mix(nebula, colC, filament * 0.85);
    nebula += colD * pow(filament, 2.0) * 0.6 * bassBoost;

    vec2 starGrid = floor(uv * 55.0);
    float starRnd = hash21(starGrid);
    float star = step(0.97, starRnd) * (0.4 + 0.6 * sin(loopT * 3.0 + starRnd * 6.28)) * uStarfield;
    nebula += vec3(star);

    nebula = (nebula * (2.51 * nebula + 0.03)) / (nebula * (2.43 * nebula + 0.59) + 0.14);
    gl_FragColor = vec4(nebula, 1.0);
}
