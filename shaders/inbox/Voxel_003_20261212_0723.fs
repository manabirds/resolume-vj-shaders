/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.5;
  
  // Isometric projection coordinates
  vec2 isoUV = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * (gridScale * 0.5);
  vec2 cellId = floor(isoUV);
  vec2 f = fract(isoUV);
  
  // 3D elevation wave looped cleanly
  float dist = length(cellId * 0.15);
  float h = sin(dist * 3.0 - loopT) * cos(cellId.x * 0.4 + loopT) * waveHeight * (1.0 + beat);
  
  // Rhombus isometric face determination
  float faceTop = step(f.x + f.y, 1.0);
  float leftShadow = mix(0.4, 0.75, f.x);
  float rightShadow = mix(0.2, 0.55, f.y);
  float faceShade = mix(mix(0.35, rightShadow, step(f.x, f.y)), 0.9 + h * 0.15, faceTop);
  
  // Matte body color with depth gradient
  vec3 baseMatte = vec3(0.04, 0.05, 0.08) * faceShade;
  
  // Hex / cube neon edge wire
  float edgeDist = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float centerDiag = abs(f.x - f.y);
  float lineWire = smoothstep(0.08, 0.0, edgeDist) + smoothstep(0.05, 0.0, centerDiag) * faceTop;
  
  vec3 neon = hsv2rgb(vec3(fract(hueShift + h * 0.1 + 0.55), 0.85, 1.0)) * neonColor.rgb;
  vec3 col = baseMatte + neon * (lineWire * wireGlow * 1.2);
  
  // Atmospheric depth falloff keeping center clean
  col *= smoothstep(1.5, 0.3, length(uv));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
