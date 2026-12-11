/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 2.5D Isometric Voxel Cube Wave Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 35.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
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
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.4;
  
  mat2 iso = mat2(1.0, 0.577350269, -1.0, 0.577350269);
  vec2 guv = iso * uv * gridScale;
  vec2 gid = floor(guv);
  vec2 f = fract(guv) - 0.5;
  
  vec2 center = gid / gridScale;
  float dist = length(center);
  float elev = sin(dist * 5.0 - t + sin(center.x * 3.0 + t * 0.5)) * 0.5 + 0.5;
  elev = pow(elev, 2.0) * waveHeight * (1.0 + beat);
  
  float faceTop = step(f.x + f.y, 0.0) * step(-f.x + f.y, 0.0);
  float faceLeft = step(f.x, 0.0) * (1.0 - faceTop);
  float faceRight = (1.0 - faceLeft) * (1.0 - faceTop);
  
  float shade = faceTop * 0.95 + faceLeft * 0.55 + faceRight * 0.35;
  shade *= (0.3 + 0.7 * elev);
  
  float edge = 1.0 - smoothstep(0.0, 0.08, min(abs(f.x), min(abs(f.y), abs(f.x + f.y))));
  vec3 nColor = hsv2rgb(vec3(fract(elev * 0.6 + hueShift), 0.85, 1.0)) * neonColor.rgb;
  
  vec3 col = vec3(0.02, 0.03, 0.05) * shade;
  col += nColor * edge * edgeGlow;
  col += nColor * elev * 0.25;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
