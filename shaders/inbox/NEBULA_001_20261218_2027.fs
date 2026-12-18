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
mat2 rot(float a) { float s = sin(a), c = cos(a); return mat2(c, -s, s, c); }

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p, vec2 loopVec) {
    float v = 0.0, amp = 0.5;
    mat2 r = rot(0.55);
    for (int i = 0; i < 4; i++) {
        v += amp * noise(p + loopVec);
        p = r * p * 2.03;
        amp *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 loopVec = vec2(cos(t), sin(t)) * 0.7;
    
    vec2 p = uv * uScale;
    float baseGas = fbm(p, loopVec);
    float filNoise = fbm(p * 1.8 + vec2(1.3, 3.2), -loopVec * 1.2);
    float filament = pow(1.0 - abs(filNoise * 2.0 - 1.0), 3.0);
    
    float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    float density = (baseGas * uDensity + filament * 0.8) * (1.0 + bass * 0.6);
    
    vec3 col = 0.5 + 0.5 * cos(6.28318 * (vec3(0.6, 0.8, 0.95) + density * 0.4));
    col *= density;
    
    vec2 starGrid = fract(uv * 45.0) - 0.5;
    vec2 starID = floor(uv * 45.0);
    float starH = hash21(starID);
    float star = smoothstep(0.04, 0.0, length(starGrid)) * step(0.96, starH) * uStarfield;
    col += vec3(star * (sin(starH * 60.0 + t * 3.0) * 0.5 + 0.5));
    
    gl_FragColor = vec4(col, 1.0);
}
