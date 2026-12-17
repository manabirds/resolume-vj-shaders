/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 2.5D Isometric Voxel Cube Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cubeScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    // Isometric grid projection
    vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * cubeScale * 0.5;
    vec2 cell = floor(iso);
    vec2 f = fract(iso);
    
    float wave = sin(cell.x * 0.35 + t) * cos(cell.y * 0.35 - t) * waveHeight;
    wave += sin((cell.x + cell.y) * 0.2 + t * 2.0) * 0.4 * (1.0 + audioBass * 0.5);
    
    // Hexagonal cube face decomposition
    float dEdge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
    float edgeGlow = exp(-dEdge * 16.0);
    
    // Directional shading
    float shade = 0.25;
    if (f.x > f.y && (1.0 - f.x) > f.y) shade = 0.9;      // Top
    else if (f.x > f.y) shade = 0.6;                       // Right
    else shade = 0.4;                                      // Left
    
    vec3 baseCol = 0.5 + 0.5 * cos(wave * 1.5 + vec3(0.0, 2.0, 4.0) + hueShift * 6.28318);
    vec3 col = baseCol * shade * 0.6;
    col += vec3(0.0, 0.9, 1.0) * edgeGlow * glowIntensity * 1.5;
    
    col = col / (col + vec3(0.8));
    gl_FragColor = vec4(col, 1.0);
}
