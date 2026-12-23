/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Electric Arc Plasma Filaments [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.95, 0.4, 1.0, 1.0] }
  ]
}*/
const float PI = 3.14159265359;

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

float ridgedFbm(vec2 p) {
    float sum = 0.0;
    float amp = 1.0;
    for (int i = 0; i < 4; i++) {
        float n = abs(noise(p) * 2.0 - 1.0);
        sum += (1.0 - n) * amp;
        amp *= 0.5;
        p *= 2.1;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    // Radial fold symmetry
    float angle = atan(uv.y, uv.x);
    float r = length(uv) * uScale;
    float sector = 2.0 * PI / uSymmetry;
    angle = abs(mod(angle, sector) - 0.5 * sector);
    vec2 p = vec2(cos(angle), sin(angle)) * r;
    
    // Domain warped ridged multifractal electric discharge
    vec2 loopCirc = vec2(cos(t), sin(t)) * 0.8;
    vec2 warp = vec2(ridgedFbm(p + loopCirc), ridgedFbm(p - loopCirc));
    float arc = ridgedFbm(p * 1.5 + warp * 1.8 + loopCirc);
    
    // Filaments sharpness & intensity
    float filament = pow(arc * 0.5, uTightness) * (2.5 + audio * 4.0);
    
    vec3 col = mix(primaryColor.rgb, accentColor.rgb, sin(r * 2.0 - t) * 0.5 + 0.5) * filament;
    col += vec3(1.0) * pow(filament, 2.5) * 0.8; // White hot core
    
    // Black floor clipping
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
