/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 } ] }*/

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    float t = TIME * speed;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    
    // Rotating radar grid rings
    float ringDist = abs(r - 0.4);
    float rings = smoothstep(0.02, 0.0, ringDist);
    float ringDetails = sin(r * 40.0 - t * 4.0);
    rings *= max(0.0, ringDetails);
    
    // HUD target lock crosshair
    float crossH = smoothstep(0.005, 0.0, abs(uv.x)) * step(r, 0.6) * step(0.2, r);
    float crossV = smoothstep(0.005, 0.0, abs(uv.y)) * step(r, 0.6) * step(0.2, r);
    
    // Radar sweep line
    float sweepAngle = mod(t * 1.5, 6.28318);
    float angleDiff = mod(a - sweepAngle + 3.14159, 6.28318) - 3.14159;
    float sweep = smoothstep(-0.5, 0.0, angleDiff) * step(angleDiff, 0.0) * smoothstep(0.7, 0.0, r);
    
    // Hexagonal / complex geometric shapes
    float hex = sin(a * complexity + t) * 0.1 + 0.5;
    float hexMask = smoothstep(hex - 0.02, hex, r) * smoothstep(hex + 0.02, hex, r);
    
    // Color composition
    vec3 baseColor = vec3(0.1, 0.8, 0.9) + 0.3 * vec3(sin(hueShift * 6.28), cos(hueShift * 6.28), 0.5);
    vec3 alertColor = vec3(0.9, 0.2, 0.3);
    
    col += baseColor * rings * 0.8;
    col += baseColor * (crossH + crossV) * 1.0;
    col += alertColor * sweep * 1.5;
    col += baseColor * hexMask * glowIntensity;
    
    // Vignette & scanlines
    col *= smoothstep(1.0, 0.2, r);
    float scanline = sin(gl_FragCoord.y * 2.0) * 0.15 * scanlines;
    col -= scanline;
    
    // Output alpha as luma mapping for Layer 3 compatibility
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), clamp(alpha, 0.0, 1.0));
}