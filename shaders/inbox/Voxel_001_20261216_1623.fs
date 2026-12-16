/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 3D Isometric Voxel Cube Wave Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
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
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  mat2 iso = mat2(0.8660254, -0.5, 0.8660254, 0.5);
  vec2 isoUV = iso * uv * gridScale;
  
  vec2 id = floor(isoUV);
  vec2 st = fract(isoUV) - 0.5;
  
  float h = sin(id.x * 0.5 + id.y * 0.5 + loopT) * waveHeight + audioBass * 0.2;
  
  float topFace = step(st.y, h) * step(-0.4, st.x) * step(st.x, 0.4);
  float leftFace = step(st.x, 0.0) * step(-0.5, st.y);
  float rightFace = step(0.0, st.x) * step(-0.5, st.y);
  
  vec3 col = vec3(0.02);
  vec3 mainCol = hsv2rgb(vec3(fract(hueShift + (id.x + id.y) * 0.05), 0.8, 1.0)) * primaryColor.rgb;
  
  col += mainCol * 0.6 * topFace;
  col += mainCol * 0.3 * leftFace;
  col += mainCol * 0.1 * rightFace;
  
  float edge = smoothstep(0.03, 0.0, abs(abs(st.x) - 0.45)) + smoothstep(0.03, 0.0, abs(st.y - h));
  col += mainCol * edge * edgeGlow;
  
  gl_FragColor = vec4(col, 1.0);
}
