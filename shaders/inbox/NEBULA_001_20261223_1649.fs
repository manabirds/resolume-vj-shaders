/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep space ionized gas nebula with fine stardust",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise2D(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    float a = hash21(i);
    float b = hash21(i + vec2(1.0, 0.0));
    float c = hash21(i + vec2(0.0, 1.0));
    float d = hash21(i + vec2(1.0, 1.0));
    return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float fbm(vec2 p, mat2 m) {
    float v = 0.0, amp = 0.5;
    for (int i = 0; i < 5; i++) {
        v += amp * noise2D(p);
        p = m * p * 2.02;
        amp *= 0.5;
    }
    return v;
}

vec3 cosPalette(float t) {
    vec3 a = vec3(0.08, 0.04, 0.15);
    vec3 b = vec3(0.45, 0.35, 0.55);
    vec3 c = vec3(1.0, 1.0, 0.8);
    vec3 d = vec3(0.0, 0.33, 0.67);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 circ = vec2(cos(loopT), sin(loopT));
    
    mat2 rotM = rot2D(0.55);
    vec2 pGas = uv * uScale + circ * 0.35;
    
    float baseGas = fbm(pGas, rotM) * uDensity;
    float ridgeNoise = fbm(pGas * 1.8 + vec2(circ.y, -circ.x) * 0.4, rotM);
    float filaments = pow(1.0 - abs(ridgeNoise * 2.0 - 1.0), 3.0);
    
    float audioShaped = pow(clamp(uAudioLow + audioBass * 0.5, 0.0, 1.0), 2.5);
    filaments += filaments * audioShaped * 2.0;
    
    float totalGas = baseGas * 0.7 + filaments * 0.9;
    vec3 col = cosPalette(totalGas + hueShift);
    col += vec3(0.1, 0.8, 1.0) * filaments * 0.6;
    col += vec3(1.0, 0.75, 0.3) * pow(filaments, 2.0) * 0.4;
    
    vec2 starP = uv * 35.0;
    vec2 starID = floor(starP);
    float starRnd = hash21(starID);
    float starDist = length(fract(starP) - 0.5);
    float starTwinkle = 0.5 + 0.5 * sin(starRnd * 62.8 + loopT * 4.0);
    float stars = smoothstep(0.07, 0.01, starDist) * step(0.92, starRnd) * starTwinkle * uStarfield;
    col += vec3(0.9, 0.95, 1.0) * stars * 1.5;
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
