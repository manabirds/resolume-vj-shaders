/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0 + phase) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  // Isometric projection coordinates
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * uGridScale;
  vec2 id = floor(iso);
  vec2 f = fract(iso);
  
  // Heightmap wave logic
  float distFromCenter = length(id / uGridScale);
  float h = sin(id.x * 0.3 + tCircle.x * 2.0) * cos(id.y * 0.3 + tCircle.y * 2.0) * uWaveHeight;
  h += (audioBass + audioVolume) * 0.5 * sin(distFromCenter * 3.0 - tCircle.x * 4.0);
  
  // Cube face regioning
  float side = 0.0;
  vec3 faceColor = vec3(0.05); // Dark matte faces
  if (f.x + f.y > 1.0) {
    side = 1.0; // Top face
    faceColor = vec3(0.18);
  } else if (f.x > f.y) {
    side = 2.0; // Right face
    faceColor = vec3(0.10);
  } else {
    side = 3.0; // Left face
    faceColor = vec3(0.06);
  }
  
  // Wireframe neon edge rendering
  float edgeD = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float edge = smoothstep(0.08, 0.02, edgeD);
  
  vec3 baseColor = hsv2rgb(vec3(hueShift + h * 0.1, 0.85, 1.0)) * primaryColor.rgb;
  vec3 col = faceColor + edge * baseColor * uEdgeGlow * (1.2 + h * 0.4);
  
  col *= smoothstep(1.5, 0.3, length(uv)); // Soft background vignette
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
