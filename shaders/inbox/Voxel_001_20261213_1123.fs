/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.0, 1.0] },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
// Hexagonal 2.5D isometric projection
vec4 hexGrid(vec2 p) {
    vec2 s = vec2(1.0, 1.7320508);
    vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
    vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
    return dot(h.xy, h.xy) < dot(h.zw, h.zw) ? vec4(h.xy, hC.xy) : vec4(h.zw, hC.zw + vec2(0.5, 0.5));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    // Isometric tilt
    vec2 isoP = vec2(uv.x * 0.866025 - uv.y * 0.5, uv.x * 0.866025 + uv.y * 0.5) * gridScale;
    
    vec4 h = hexGrid(isoP);
    vec2 id = h.zw;
    
    float wave = sin(length(id) * 0.6 - t * 2.0 + phase * 3.14159) * waveHeight * (1.0 + 0.3 * audioBass);
    
    // 3D Isometric Facet Shading
    float faceAngle = atan(h.y, h.x);
    float sector = floor(mod(faceAngle + 3.1415926, 6.2831853) / 2.094395);
    
    float shade = 0.4;
    if (sector == 0.0) shade = 0.95; // Top face
    else if (sector == 1.0) shade = 0.65; // Left face
    else shade = 0.35; // Right face
    
    vec3 baseCol = mix(vec3(0.04), vec3(0.12), shade);
    
    // Wireframe glowing cube edges
    float rHex = max(abs(h.x) * 1.7320508 + abs(h.y), abs(h.y) * 2.0);
    float edgeD = abs(rHex - 1.0);
    float glow = edgeGlow / (edgeD + edgeGlow);
    
    vec3 edgeC = mix(edgeColor.rgb, accentColor.rgb, sin(length(id) * 0.4 + t) * 0.5 + 0.5);
    vec3 col = baseCol + edgeC * glow * (0.8 + 0.4 * audioHigh);
    
    gl_FragColor = vec4(col, 1.0);
}
