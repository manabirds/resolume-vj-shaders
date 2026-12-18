/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }
  ]
}*/
vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67) + hueShift));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // 3D Isometric transformation
  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 p = iso * (uv * scale);
  
  // Hex / Isometric diamond lattice coordinates
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  
  // Wave height field calculation based on grid center
  float dist = length(id * 0.15);
  float h = sin(dist * 2.0 - loopTime) * cos(id.x * 0.3 + loopTime * 0.5) * waveHeight;
  h += beatPulse * 0.5 * sin(id.y * 0.5 + loopTime);
  
  // Determine cube face (Top, Left, Right)
  float edge = 0.0;
  vec3 faceCol = vec3(0.0);
  
  // Rhombus decomposition
  float d1 = abs(f.x + f.y);
  float d2 = abs(f.x - f.y);
  float d3 = max(abs(f.x), abs(f.y));
  
  // Shading based on orientation and elevation
  float shade = 0.5 + 0.5 * sin(h + id.x * 0.2);
  vec3 base = mix(primaryColor.rgb, accentColor.rgb, clamp(shade + h * 0.3, 0.0, 1.0));
  
  if (f.y > abs(f.x) * 0.577) {
    faceCol = base * 0.95; // Top face (brightest)
    edge = smoothstep(0.46, 0.49, f.y);
  } else if (f.x < 0.0) {
    faceCol = base * 0.35; // Left face (shadow)
    edge = smoothstep(0.46, 0.49, -f.x);
  } else {
    faceCol = base * 0.65; // Right face (mid)
    edge = smoothstep(0.46, 0.49, f.x);
  }
  
  // Neon grid edges
  vec3 edgeCol = palette(h * 0.2 + hueShift + dist * 0.05) * 1.8;
  vec3 finalColor = faceCol * 0.25 + edgeCol * edge * edgeGlow;
  
  // Soft distance attenuation
  finalColor *= smoothstep(1.3, 0.2, length(uv));
  
  gl_FragColor = vec4(finalColor, 1.0);
}
