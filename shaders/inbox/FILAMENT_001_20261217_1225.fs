/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.2, 0.75, 1.0, 1.0] },
    { "NAME": "arcGlowColor", "TYPE": "color", "DEFAULT": [0.9, 0.25, 1.0, 1.0] }
  ]
}*/
float hash2D(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float smoothNoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash2D(i);
    float b = hash2D(i + vec2(1.0, 0.0));
    float c = hash2D(i + vec2(0.0, 1.0));
    float d = hash2D(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

vec3 acesFilm(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 circT = vec2(cos(t), sin(t));
    float audioMod = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);
    
    // Radial folding symmetry
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float sector = 6.2831853 / uSymmetry;
    a = abs(mod(a, sector) - 0.5 * sector);
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    // 3 Octaves of Ridged Multifractal discharge veins
    float filament = 0.0;
    float amp = 1.0;
    float freq = 1.0;
    for (int i = 0; i < 3; i++) {
        vec2 warp = vec2(smoothNoise(p * freq + circT), smoothNoise(p * freq - circT));
        float n = smoothNoise(p * freq + warp * 1.5);
        float ridge = 1.0 - abs(n * 2.0 - 1.0);
        filament += pow(ridge, uTightness) * amp;
        freq *= 2.1;
        amp *= 0.55;
    }
    
    // Spark discharge intensity
    filament *= (1.0 + audioMod * 1.5);
    float core = pow(filament, 2.0);
    float aura = filament * 0.6;
    
    vec3 col = plasmaColor.rgb * core * 2.5 + arcGlowColor.rgb * aura;
    col = acesFilm(col);
    
    // Smoothstep black-floor clipping
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.09, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
