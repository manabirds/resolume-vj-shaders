/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Mandala Tunnel (Layer 3 Overlay)",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdPolygon(vec2 p, float n, float r) {
    float a = atan(p.x, p.y) + 3.14159265;
    float b = 6.28318530 / n;
    return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float t = TIME * speed * 0.4;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.8);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Kaleidoscope symmetry
    float n = floor(complexity);
    float sector = 6.2831853 / n;
    a = mod(a, sector) - 0.5 * sector;
    a = abs(a);
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    vec3 finalCol = vec3(0.0);
    
    // Concentric geometric tunnel layers
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float z = fract(-t * 0.5 + fi * 0.25);
        float scale = mix(4.0, 0.1, z);
        float fade = smoothstep(0.0, 0.3, z) * smoothstep(1.0, 0.7, z);
        
        vec2 pt = p * scale;
        // Apply twist along depth
        float rot = z * twist * 3.14159 + t;
        mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
        pt = m * pt;
        
        // Polygon outline distance
        float d = abs(sdPolygon(pt, n, 0.5 + beatPulse * 0.1)) - 0.02;
        float lineGlow = smoothstep(0.08, 0.0, d);
        float sharpLine = smoothstep(0.015, 0.0, d);
        
        // Color interpolation
        float hue = fract(hueShift + z * 0.3 + t * 0.1);
        vec3 baseColor = mix(primaryColor.rgb, secondaryColor.rgb, sin(fi + t) * 0.5 + 0.5);
        vec3 col = mix(baseColor, hsv2rgb(vec3(hue, 0.8, 1.0)), 0.4);
        
        finalCol += col * (sharpLine * 1.5 + lineGlow * glow) * fade;
    }
    
    // Bright center focal point
    float centerDot = smoothstep(0.04, 0.0, r);
    finalCol += primaryColor.rgb * centerDot * 2.0;
    
    // Soft vignette to ensure pitch black edges for Layer 3 blending
    finalCol *= smoothstep(1.2, 0.4, r);
    
    // Tone mapping to prevent hard whiteout
    finalCol = finalCol / (1.0 + finalCol * 0.5);
    
    // Alpha using max channel for perfect Add/Screen overlay blending
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalCol, alpha);
}