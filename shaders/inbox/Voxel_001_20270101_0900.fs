/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer4 / Main Visual] Full-frame isometric prism columns surge in crisp stepped terraces across an analytical hexagonal grid, sharply shaded on top, left, and right faces by interfering wave trains.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uNeonEdge", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float kick = shapeAudio(uAudioLow) * 0.4;
    float mid = shapeAudio(uAudioMid) * 0.3;
    
    // Isometric 2.5D coordinate mapping
    vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * (uGridScale * 0.5);
    vec2 cell = floor(iso);
    vec2 f = fract(iso);
    
    // Standing wave interference heightmap
    float t = TIME * uSpeed;
    vec2 w1 = cell * 0.2 + vec2(t * 0.5, t * 0.3);
    vec2 w2 = cell * 0.15 - vec2(t * 0.4, -t * 0.6);
    float h = (sin(w1.x) * cos(w1.y) + sin(w2.x + w2.y)) * 0.5;
    h += kick * sin(length(cell) * 0.3 - t * 2.0) * 0.5;
    
    // 3D Isometric cube face segmentation (Top, Left, Right)
    float face = 0.0; // 0: Top, 1: Left, 2: Right
    float edgeDist = 0.0;
    
    if (f.x + f.y < 1.0) {
        face = 0.0; // Top face
        edgeDist = min(min(f.x, f.y), 1.0 - (f.x + f.y));
    } else if (f.x > f.y) {
        face = 1.0; // Right face
        edgeDist = min(min(1.0 - f.x, f.y), f.x - f.y);
    } else {
        face = 2.0; // Left face
        edgeDist = min(min(1.0 - f.y, f.x), f.y - f.x);
    }
    
    // Face directional lighting
    vec3 baseCol = vec3(0.04, 0.06, 0.1);
    float light = (face == 0.0) ? 0.75 + h * 0.3 : (face == 1.0 ? 0.45 : 0.25);
    vec3 faceCol = baseCol * light;
    
    // Stepped terrace neon perimeter rims
    float edgeLine = smoothstep(0.08, 0.01, edgeDist);
    vec3 neonCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), sin(h * 3.14 + t) * 0.5 + 0.5);
    neonCol += vec3(0.3, 0.7, 1.0) * mid;
    
    vec3 col = faceCol + neonCol * edgeLine * uNeonEdge;
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
