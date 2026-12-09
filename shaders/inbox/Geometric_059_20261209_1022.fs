/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.7, 1.0] }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    // Audio pulse & beat modulation
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.35 + 0.65 * audioBass);
    float t = TIME * speed * 0.4 + (audioVolume * 0.15);
    
    // Polar coordinate transform with kaleidoscope fold
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Symmetrical folding
    float sym = max(3.0, floor(symmetry + 0.5));
    float sector = 6.2831853 / sym;
    a = mod(a + 3.14159265, sector) - 0.5 * sector;
    a = abs(a);
    
    // Reconstruct folded UV & twist along depth
    vec2 p = vec2(cos(a), sin(a)) * r;
    float z = 1.0 / max(r, 0.02) + t * 2.0;
    p *= rot(z * twist * 0.2 + beatPulse * 0.3);
    
    // Raymarch-like pseudo-3D fractal lattice slicing
    vec3 col = vec3(0.0);
    float depthFade = exp(-r * 1.4);
    
    // Iterative sacred geometric rings
    float acc = 0.0;
    for(int i = 0; i < 4; i++) {
        float fi = float(i);
        vec2 gp = p * (1.5 + fi * 0.8) * ringDensity;
        gp = abs(fract(gp - 0.5) - 0.5);
        
        // Octagonal & diamond structural distance
        float d1 = abs(gp.x + gp.y - 0.45);
        float d2 = abs(max(gp.x, gp.y) - 0.35);
        float edge = min(d1, d2) - beatPulse * 0.03;
        
        // Sharp luminous wireframe
        float wire = smoothstep(0.06, 0.002, edge);
        float glow = 0.015 / (edge * edge + 0.008);
        
        acc += (wire * 1.4 + glow * glowIntensity) / (1.0 + fi * 0.6);
    }
    
    // Color grading with ISF color inputs and dynamic spectrum
    vec3 baseTheme = mix(primaryColor.rgb, accentColor.rgb, sin(z * 0.8 + hueShift * 6.283) * 0.5 + 0.5);
    vec3 spectral = hsv2rgb(vec3(fract(hueShift + z * 0.08 + audioMed * 0.2), 0.8, 1.0));
    vec3 finalGlow = mix(baseTheme, spectral, 0.4) * acc;
    
    // Depth shading & subtle central core glow
    col = finalGlow * smoothstep(0.03, 0.35, r) * (0.8 + 0.4 * depthFade);
    col += primaryColor.rgb * pow(depthFade, 3.0) * (0.4 + beatPulse * 0.8) * smoothstep(0.02, 0.15, r);
    
    // Dark background preservation & highlight compression
    col = max(vec3(0.0), col);
    col = col / (1.0 + col * 0.35);
    
    gl_FragColor = vec4(col, 1.0);
}