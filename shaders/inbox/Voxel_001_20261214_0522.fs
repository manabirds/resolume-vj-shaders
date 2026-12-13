/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "gridSize", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 } ] }*/
vec3 neonPalette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    
    // Isometric projection coordinate transform
    vec2 isoCoord = vec2(uv.x * 1.1547 + uv.y * 0.57735, uv.y * 1.1547);
    vec2 p = isoCoord * gridSize;
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    // Undulating wave height based on position and time
    float distFromCenter = length(ip);
    float h = sin(distFromCenter * 0.4 - t) * waveHeight;
    h += cos(ip.x * 0.3 + t * 0.5) * sin(ip.y * 0.3 - t * 0.5) * (waveHeight * 0.5);
    h *= (1.0 + audioBass * 0.5);
    
    // 3D Isometric Cube Shading
    float edge = max(abs(fp.x), abs(fp.y));
    float cubeFace = smoothstep(0.4, 0.48, edge);
    
    vec3 col = vec3(0.0);
    if (edge < 0.48) {
        // Top vs side shading
        float shade = 0.3 + 0.7 * clamp(h, 0.0, 1.0);
        if (fp.x > fp.y) shade *= 0.8;
        if (fp.x < -0.3) shade *= 0.6;
        
        vec3 baseColor = neonPalette(distFromCenter * 0.05 + hueShift);
        col = baseColor * shade;
    }
    
    // Crisp glowing neon edges
    float glow = smoothstep(0.42, 0.48, edge);
    vec3 edgeColor = neonPalette(distFromCenter * 0.05 + hueShift + 0.3);
    col += edgeColor * glow * (1.5 + audioHigh * 2.0);
    
    // Vignette and glow control
    col *= smoothstep(1.2, 0.3, length(uv));
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
