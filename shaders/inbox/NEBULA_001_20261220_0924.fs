/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Ionized Gas Nebula & Stardust Main Visual Loop [Layer4]",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p, vec2 tCirc) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; i++) {
        v += a * noise(p + tCirc * 0.3);
        p = rot * p * 2.05;
        a *= 0.5;
    }
    return v;
}

vec3 cosinePal(float t, float shift) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0 + shift, 0.33 + shift, 0.67 + shift);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));

    vec2 p = uv * uScale;
    float gas = fbm(p, tCirc) * uDensity;
    float ridged = pow(1.0 - abs(fbm(p + vec2(3.1, 1.7), tCirc) * 2.0 - 1.0), 3.0);

    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 2.5;
    float totalGas = (gas * 0.8 + ridged * 1.5) * (1.0 + bassBoost);

    vec3 nebCol = cosinePal(totalGas * 0.4 + tCirc.x * 0.1, hueShift);
    vec3 col = totalGas * nebCol * 1.4;

    vec2 starGrid = floor(uv * 70.0);
    float starRnd = hash21(starGrid);
    float star = step(0.985, starRnd) * pow(hash21(starGrid + 1.2), 6.0) * uStarfield;
    col += star * vec3(1.0, 0.95, 0.9) * 2.0;

    col += vec3(0.015, 0.01, 0.035);
    col = col / (1.0 + col * 0.5);
    gl_FragColor = vec4(col, 1.0);
}
