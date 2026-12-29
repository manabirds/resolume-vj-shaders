/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Cube Wave Field [Layer 4 Main Loop]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uHeightFactor", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.25 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass + audioBass, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    mat2 iso = mat2(1.0, 0.57735027, -1.0, 0.57735027);
    vec2 gridPos = iso * p;
    vec2 cell = floor(gridPos);
    vec2 f = fract(gridPos);
    
    vec2 wCoord = cell * 0.15;
    float wave = sin(wCoord.x * 2.0 + cos(t)) * cos(wCoord.y * 2.0 + sin(t));
    wave = wave * 0.5 + 0.5;
    wave += bass * 0.4;
    
    float isTop = step(f.x + f.y, 1.0);
    vec3 faceCol = isTop > 0.5 ? vec3(0.55, 0.6, 0.7) : (f.x > f.y ? vec3(0.2, 0.22, 0.28) : vec3(0.1, 0.12, 0.16));
    
    float edgeX = min(f.x, 1.0 - f.x);
    float edgeY = min(f.y, 1.0 - f.y);
    float edgeDiag = abs(f.x + f.y - 1.0);
    float edgeDist = min(min(edgeX, edgeY), edgeDiag);
    float edgeLine = smoothstep(uEdgeWidth, 0.005, edgeDist);
    
    vec3 neon = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.2, 0.7), clamp(wave * 1.2, 0.0, 1.0));
    neon = mix(neon, vec3(1.0, 0.8, 0.1), clamp(bass, 0.0, 1.0));
    
    vec3 col = faceCol * (0.2 + 0.8 * wave * uHeightFactor) + neon * edgeLine * 1.8;
    col *= smoothstep(1.3, 0.2, length(uv * vec2(0.8, 1.0)));
    col = (1.0 - exp(-col * 1.3));
    
    gl_FragColor = vec4(col, 1.0);
}
