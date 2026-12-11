/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "neonEdgeWidth", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  // Isometric transformation
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * gridScale * 0.5;
  vec2 f = fract(iso) - 0.5;
  vec2 id = floor(iso);
  
  float dist = length(id / gridScale);
  float h = sin(dist * 2.5 - t) * cos(id.x * 0.3 + t * 0.5) * waveHeight + beat * 0.5;
  
  // Hexagonal isometric sub-faces
  float faceTop = step(0.0, f.y - abs(f.x) * 0.57735);
  float faceLeft = step(0.0, -f.x) * (1.0 - faceTop);
  float faceRight = (1.0 - faceLeft) * (1.0 - faceTop);
  
  // 3D Directional shading
  vec3 matteShade = vec3(0.0);
  matteShade += faceTop * vec3(0.35 + 0.15 * sin(h));
  matteShade += faceLeft * vec3(0.12);
  matteShade += faceRight * vec3(0.2);
  
  // Neon edges
  float edge = 1.0 - smoothstep(0.0, neonEdgeWidth, abs(abs(f.x) * 0.57735 - f.y));
  edge = max(edge, 1.0 - smoothstep(0.0, neonEdgeWidth, abs(f.x)));
  
  vec3 neonCol = hsv2rgb(vec3(fract(dist * 0.2 + h * 0.2 + hueShift), 0.85, 1.0));
  vec3 col = matteShade * 0.4 + neonCol * edge * glowIntensity;
  
  // Layer 2 Background atmospheric vignette
  col *= smoothstep(1.5, 0.4, length(uv));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
