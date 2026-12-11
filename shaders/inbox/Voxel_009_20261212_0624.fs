/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
// Fast analytical isometric 2.5D cube field
vec4 isoHex(vec2 p) {
  const vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
  return dot(h.xy, h.xy) < dot(h.zw, h.zw) ? vec4(h.xy, hC.xy) : vec4(h.zw, hC.zw + 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  // Isometric angle projection
  vec2 isoUV = vec2(uv.x * 1.732 - uv.y, uv.x * 1.732 + uv.y) * gridScale;
  
  vec4 hex = isoHex(isoUV);
  vec2 cellId = hex.zw;
  
  // Undulating 3D wave animation
  float distOrigin = length(cellId / gridScale);
  float wave = sin(distOrigin * 3.5 - t) * waveHeight;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;
  wave += sin(cellId.x * 0.4 + t) * cos(cellId.y * 0.4 + t) * (0.4 + beat);
  
  // Determine top, left, right isometric face shading
  vec2 f = hex.xy;
  float faceShade = 0.25;
  if (f.y > 0.0 && abs(f.x) * 1.732 < f.y) {
    faceShade = 0.9; // Top face (bright)
  } else if (f.x < 0.0) {
    faceShade = 0.45; // Left face
  } else {
    faceShade = 0.22; // Right face
  }
  
  // Sharp neon cube borders
  float edge = smoothstep(0.48, 0.52, max(abs(f.x) * 1.732 + abs(f.y), abs(f.y * 2.0)) * 0.5);
  
  vec3 nCol = neonColor.rgb;
  if (hueShift > 0.01) {
    nCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + hueShift + distOrigin * 0.2));
  }
  
  // Matte dark face + crisp neon trim
  vec3 faceCol = vec3(0.02, 0.03, 0.05) + nCol * (faceShade * (0.2 + 0.2 * wave));
  vec3 col = mix(faceCol, nCol * 1.5, edge * edgeGlow);
  
  // Depth vignette falloff
  col *= smoothstep(1.3, 0.2, length(uv));
  
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
