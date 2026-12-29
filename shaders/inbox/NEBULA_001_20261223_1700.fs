/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 4 Main Visual: Deep space nebula clouds and ionized gas filaments with stardust.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
mat2 rot(float a) { float s = sin(a), c = cos(a); return mat2(c, -s, s, c); }

float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123); }

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = rot(0.7) * p * 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 palette(float t) {
    vec3 d = vec3(0.3, 0.2, 0.5);
    vec3 e = vec3(0.9, 0.5, 0.8);
    vec3 f = vec3(0.1, 0.7, 1.0);
    vec3 g = vec3(0.8, 0.6, 0.2);
    return d + e * cos(6.28318 * (f * t + g));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale + tCircle * 0.2;
    float n = fbm(p);
    float filaments = pow(1.0 - abs(n * 2.0 - 1.0), 3.0) * uDensity;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    filaments += audioBoost * 0.8;
    
    vec3 col = palette(n + t * 0.1) * filaments;
    
    // Stardust
    vec2 st = gl_FragCoord.xy * 0.05;
    float star = step(0.97, hash(floor(st) + tCircle)) * uStarfield;
    col += vec3(star * (0.5 + 0.5 * sin(TIME * 5.0 + hash(floor(st)) * 10.0)));
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
