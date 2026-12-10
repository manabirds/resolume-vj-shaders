/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/

vec2 rotate2D(vec2 p, float a) {
    float c = cos(a), s = sin(a);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    // Audio & Phase pulsation
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmount;
    float audioReact = (audioBass * 0.4 + audioMed * 0.25) * pulseAmount;
    float t = TIME * speed * 0.5;
    
    uv *= scale * (1.0 - (beat + audioReact) * 0.15);
    
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    
    // Kaleidoscope symmetry fold
    float sym = floor(max(symmetry, 3.0));
    float sector = 6.2831853 / sym;
    angle = mod(angle + t * 0.2, sector) - 0.5 * sector;
    angle = abs(angle);
    
    // Polar coordinate reconstruction with twist
    vec2 p = vec2(cos(angle), sin(angle)) * r;
    p = rotate2D(p, r * twist - t * 0.8);
    
    // Multi-layered Sacred Geometry rings & lattices
    float d1 = abs(sin(r * 14.0 - t * 2.0 + audioBass * 1.5)) * 0.4;
    float d2 = abs(cos(p.x * 12.0) * sin(p.y * 12.0)) * 0.3;
    float poly = abs(max(abs(p.x) * 0.866025 + p.y * 0.5, abs(p.y)) - 0.45) - 0.02;
    
    // Distance field accumulation for glowing wireframe
    float shape = min(d1 + d2 * 0.5, abs(poly));
    shape = min(shape, abs(r - 0.25) - 0.008);
    shape = min(shape, abs(r - 0.55) - 0.008);
    
    // Thin sharp beam core with extended neon falloff
    float core = 0.003 / (shape + 0.003);
    float glow = 0.035 / (shape * shape * 18.0 + 0.045) * glowIntensity;
    
    // Center vignette to protect inner depth and background
    float vignette = smoothstep(0.04, 0.2, r) * smoothstep(1.3, 0.4, r);
    float light = (core * 1.2 + glow) * vignette;
    
    // Color grading & spectrum harmony
    vec3 baseColor = primaryColor.rgb;
    float hue = fract(hueShift + r * 0.4 + t * 0.1);
    vec3 spectralColor = hsv2rgb(vec3(hue, 0.85, 1.0));
    vec3 finalCol = mix(baseColor, spectralColor, 0.45) * light;
    
    // Anti-whiteout highlight preservation
    finalCol = finalCol / (1.0 + finalCol * 0.3);
    
    // Layer 3 overlay alpha calculation (Max RGB channel)
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalCol, alpha);
}