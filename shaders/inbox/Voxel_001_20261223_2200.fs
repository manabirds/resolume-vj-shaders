/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Isometric Voxel Cube Wave Background [Layer 2]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.7, 1.0] }
  ]
}*/
const float PI = 3.14159265359;
const float SQRT3 = 1.73205080757;

vec3 palette(float t) {
    return 0.5 + 0.5 * cos(6.28318 * (t + vec3(0.0, 0.33, 0.67) + hueShift));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (2.0 * PI / 8.0);
    
    // 2.5D Isometric projection grid
    vec2 isoCoord = vec2(uv.x * SQRT3 - uv.y, uv.y * 2.0) * (uScale * 0.1);
    vec2 gridId = floor(isoCoord);
    vec2 gridUv = fract(isoCoord) - 0.5;
    
    float dist = length(gridId * 0.15);
    float wave = sin(dist * 4.0 - loopT) * cos(gridId.x * 0.4 + loopT * 0.5) * uWaveHeight;
    wave += sin(gridId.y * 0.6 - loopT) * 0.5;
    
    // Face assignment (Top: 0, Left: 1, Right: 2)
    int face = 0;
    float angle = atan(gridUv.y, gridUv.x);
    if (angle > PI * 0.1666 && angle < PI * 0.8333) face = 0;
    else if (angle >= -PI * 0.5 && angle <= PI * 0.1666) face = 2;
    else face = 1;
    
    // Directional shading
    float shade = 0.25;
    if (face == 0) shade = 0.85; // Top
    else if (face == 1) shade = 0.55; // Left
    else shade = 0.38; // Right
    
    // Hexagonal boundary edge detection
    vec2 p = abs(gridUv);
    float edgeDist = max(p.x * SQRT3 * 0.5 + p.y * 0.5, p.y);
    float edge = smoothstep(0.48, 0.50, edgeDist);
    
    vec3 baseCol = mix(primaryColor.rgb, accentColor.rgb, clamp(wave * 0.5 + 0.5, 0.0, 1.0));
    baseCol *= palette(dist * 0.2 + wave * 0.3);
    
    vec3 faceCol = baseCol * shade * 0.4;
    vec3 edgeCol = mix(primaryColor.rgb, vec3(1.0, 0.9, 0.6), clamp(wave, 0.0, 1.0)) * uEdgeGlow * 2.2;
    
    vec3 col = mix(faceCol, edgeCol, edge);
    // Ambient center vignette
    col *= smoothstep(1.8, 0.2, length(uv));
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
