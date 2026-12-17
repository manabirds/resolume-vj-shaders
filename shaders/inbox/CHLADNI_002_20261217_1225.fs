/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "filamentColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
float chladni(vec2 p, float n, float m, float a, float b) {
    float pi = 3.14159265;
    return a * sin(n * pi * p.x) * sin(m * pi * p.y) + b * sin(m * pi * p.x) * sin(n * pi * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioMod = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5);
    
    // Seamless morphing of vibration parameters
    float a = cos(t);
    float b = sin(t);
    float n = uModeN + sin(t * 0.5) * 0.5;
    float m = uModeM + cos(t * 0.5) * 0.5;
    
    // Evaluate function
    float f = chladni(p, n, m, a, b);
    
    // Finite difference gradient for uniform filament thickness
    vec2 eps = vec2(0.002, 0.0);
    vec2 grad = vec2(
        chladni(p + eps.xy, n, m, a, b) - chladni(p - eps.xy, n, m, a, b),
        chladni(p + eps.yx, n, m, a, b) - chladni(p - eps.yx, n, m, a, b)
    ) / (2.0 * eps.x);
    
    float gradLen = max(length(grad), 0.0001);
    float dist = abs(f) / gradLen;
    
    // Razor filament and electric glow
    float width = uLineWidth * (1.0 + audioMod * 0.5);
    float core = smoothstep(width, 0.0, dist);
    float glow = exp(-dist * (15.0 / (width * 20.0 + 0.1))) * 0.7;
    
    vec3 c1 = vec3(0.5, 0.5, 0.5);
    vec3 c2 = vec3(0.5, 0.5, 0.5);
    vec3 c3 = vec3(1.0, 1.0, 1.0);
    vec3 c4 = vec3(0.2, 0.5, 0.8) + hueShift;
    vec3 shiftCol = c1 + c2 * cos(6.2831853 * (c3 * (f * 0.5) + c4));
    
    vec3 col = mix(filamentColor.rgb, shiftCol, 0.4) * (core * 1.5 + glow) * (1.0 + audioMod * 0.6);
    
    // Black floor clip and max-channel alpha
    col = max(col - vec3(0.02), vec3(0.0));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
