/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 logarithmic spiral plasma vortex visual loop",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFBM(vec2 p) {
    float sum = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++) {
        float n = noise(p);
        sum += pow(1.0 - abs(n * 2.0 - 1.0), 2.5) * amp;
        p *= 2.1;
        amp *= 0.5;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * TWO_PI / 8.0;
    float lowBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    // Logarithmic spiral transformation
    float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms - t * 2.0 - lowBoost * 1.5;
    vec2 pGrid = vec2(spiralCoord, r * 3.0 - t);
    
    float plasma = ridgedFBM(pGrid);
    float filament = pow(sin(spiralCoord * 0.5 + plasma * 3.0) * 0.5 + 0.5, 3.0);

    // Color mapping: electric cyan, deep sapphire, royal violet, warm gold
    vec3 cCyan = vec3(0.0, 0.85, 1.0);
    vec3 cSapphire = vec3(0.05, 0.15, 0.6);
    vec3 cViolet = vec3(0.55, 0.05, 0.85);
    vec3 cGold = vec3(1.0, 0.75, 0.2);

    vec3 col = mix(cSapphire, cCyan, filament);
    col = mix(col, cViolet, sin(theta * 2.0 + t) * 0.5 + 0.5);
    
    // Center pulse and core radiation
    float core = exp(-r * (4.5 - lowBoost * 2.0)) * uGlow;
    col += cGold * core * 1.8;
    col += cCyan * (filament * 0.8 / (r + 0.1)) * uGlow;

    // Vignette & contrast compression
    col = col / (1.0 + col * 0.4);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
