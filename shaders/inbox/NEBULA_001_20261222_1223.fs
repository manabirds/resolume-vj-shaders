/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep Space Nebula and Filament Stardust",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(27.619, 57.583))) * 43758.5453);
}

float n2d(vec2 p) {
    vec2 id = floor(p);
    vec2 lv = fract(p);
    vec2 u = lv * lv * (3.0 - 2.0 * lv);
    return mix(mix(hash21(id), hash21(id + vec2(1.0, 0.0)), u.x),
               mix(hash21(id + vec2(0.0, 1.0)), hash21(id + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p, vec2 tCirc) {
    float v = 0.0;
    float a = 0.5;
    mat2 r = rot2D(0.5);
    for (int i = 0; i < 4; i++) {
        v += a * n2d(p + tCirc);
        p = r * p * 2.1;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    float gas = fbm(p, tCirc) * uDensity;
    
    // Ridged filaments
    float ridge = 1.0 - abs(gas * 2.0 - 1.0);
    ridge = pow(ridge, 3.0);
    
    // Stardust
    vec2 grid = floor(uv * 60.0);
    float star = step(0.97, hash21(grid)) * pow(hash21(grid + 1.2), 4.0) * uStarfield;
    
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 colGas = mix(vec3(0.05, 0.02, 0.2), vec3(0.0, 0.7, 0.8), gas);
    vec3 colFilament = vec3(0.9, 0.3, 0.8) * ridge * (1.2 + kick * 2.0);
    vec3 col = colGas + colFilament + vec3(star);
    
    gl_FragColor = vec4(col, 1.0);
}
