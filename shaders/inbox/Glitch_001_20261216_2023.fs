/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB chromatic split and cyber stream slice visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "splitOffset", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float hash1(float n) { return fract(sin(n) * 43758.5453123); }

float pattern(vec2 p, float t) {
    float gridY = floor(p.y * 30.0);
    float shift = sin(gridY * 1.3 + t * 4.0) * hash1(gridY * 8.1);
    p.x += shift * 0.4;
    float bars = step(0.65, sin(p.x * 20.0 + t * 12.0) * sin(p.y * 15.0));
    float lines = step(0.92, fract(p.y * streamDensity + t * 6.0));
    return max(bars, lines);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    // Glitch slice offset
    float sliceBlock = floor(uv.y * 12.0);
    float sliceTrigger = step(0.75, sin(sliceBlock * 3.4 + t * 8.0));
    float sliceShift = (hash1(sliceBlock + floor(t * 8.0)) - 0.5) * glitchIntensity * sliceTrigger;
    uv.x += sliceShift * 0.25 * (1.0 + audioBass);
    
    float disp = splitOffset * (1.0 + audioHigh * 0.8);
    vec2 uvR = uv + vec2(disp, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(disp, 0.0);
    
    float r = pattern(uvR, t);
    float g = pattern(uvG, t + 0.02);
    float b = pattern(uvB, t + 0.04);
    
    vec3 col = vec3(r, g * 0.9, b * 1.2);
    
    // Hex/crosshatch cyber overlay
    float scanline = sin(gl_FragCoord.y * 1.5) * 0.15 + 0.85;
    col *= scanline;
    
    vec3 tint = 0.5 + 0.5 * cos(6.2831853 * (hueShift + vec3(0.0, 0.33, 0.67)));
    col = mix(col, col * tint * 2.0, 0.45) * glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
