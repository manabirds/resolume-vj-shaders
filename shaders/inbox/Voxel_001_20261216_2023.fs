/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 2.5D analytical isometric voxel cube field background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    // Isometric projection matrix
    vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridScale * 0.5;
    vec2 cell = floor(iso);
    vec2 f = fract(iso);
    
    float h = sin(cell.x * 0.4 + t * 2.0) * cos(cell.y * 0.4 + t * 2.0) * waveHeight;
    h += audioBass * 0.4 * sin(length(cell) * 0.5 - t * 4.0);
    
    // Isometric cube faces (Top, Left, Right)
    float edge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
    float isTop = step(f.x + f.y, 1.0);
    
    vec3 faceShade = isTop > 0.5 ? vec3(0.55, 0.6, 0.65) : (f.x > f.y ? vec3(0.25, 0.28, 0.32) : vec3(0.12, 0.14, 0.18));
    faceShade *= 0.5 + 0.5 * (h * 0.3 + 0.5);
    
    vec3 wire = smoothstep(0.08, 0.0, edge) * neonColor.rgb * edgeGlow * (1.2 + audioHigh);
    
    vec3 tint = 0.5 + 0.5 * cos(6.2831853 * (hueShift + h * 0.2 + vec3(0.0, 0.33, 0.67)));
    vec3 col = faceShade * tint + wire;
    
    gl_FragColor = vec4(col, 1.0);
}
