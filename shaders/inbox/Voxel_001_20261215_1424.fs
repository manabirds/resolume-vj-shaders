/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * pulse;
  
  // Isometric coordinate transform
  mat2 iso = mat2(1.0, -0.57735, 1.0, 0.57735);
  vec2 p = iso * (uv * gridScale);
  vec2 id = floor(p);
  vec2 f = fract(p);
  
  // Wave height calculation for each isometric column
  float dist = length(id / gridScale * 2.0);
  float w = sin(dist * 4.0 - t * 2.0) * waveHeight * (1.0 + beat * 0.6);
  w += cos(id.x * 0.4 + t) * 0.4;
  
  // Determine top, left, right face of 2.5D hexagonal isometric cube
  float faceShade = 0.2;
  vec3 edgeColor = hsv2rgb(vec3(fract(dist * 0.2 + hueShift + t * 0.1), 0.8, 1.0));
  
  float edge = 0.0;
  vec3 col = vec3(0.01, 0.01, 0.02);
  
  if (f.x + f.y < 1.0) {
    faceShade = 0.85; // Top face
    edge = max(smoothstep(0.05, 0.0, f.x), smoothstep(0.05, 0.0, f.y));
  } else if (f.x > f.y) {
    faceShade = 0.45; // Right face
    edge = max(smoothstep(0.95, 1.0, f.x), smoothstep(0.05, 0.0, f.y));
  } else {
    faceShade = 0.3;  // Left face
    edge = max(smoothstep(0.95, 1.0, f.y), smoothstep(0.05, 0.0, f.x));
  }
  
  vec3 cubeBase = vec3(0.06, 0.08, 0.12) * (1.0 + w * 0.3);
  col = cubeBase * faceShade + edgeColor * edge * edgeGlow * (1.0 + beat * 0.8);
  col += edgeColor * exp(-abs(w) * 2.0) * 0.15;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
