/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.003, "MAX": 0.04 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "geoColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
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
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioMed * 0.4;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Kaleidoscope angular folding
  float sector = 6.2831853 / symmetry;
  a = abs(mod(a + loopT * 0.25, sector) - sector * 0.5);
  vec2 foldUV = vec2(cos(a), sin(a)) * r;
  
  // Repeating perspective tunnel logarithmic rings
  float logR = -log(max(r, 0.001)) * 0.7 + loopT * (tunnelDepth / 6.2831853);
  float ringId = floor(logR);
  float ringFrac = fract(logR);
  
  float dRing = abs(ringFrac - 0.5) - lineWidth * (1.0 + beat);
  
  // Radial faceted lattice lines
  float dRay = abs(sin(foldUV.y * 18.0 + loopT)) * r - (lineWidth * 0.5);
  float dHex = abs(foldUV.x * 0.866025 + foldUV.y * 0.5 - 0.25);
  
  float dMesh = min(abs(dRing), min(abs(dRay), abs(dHex)));
  float wire = lineWidth / (dMesh + 0.006);
  
  // Pure Black BG with vibrant glow
  vec3 colBase = hsv2rgb(vec3(fract(hueShift + ringId * 0.08 + loopT * 0.1), 0.85, 1.0)) * geoColor.rgb;
  vec3 col = colBase * (wire * glowIntensity * 0.5);
  
  // Smooth center aperture to keep clean blend
  col *= smoothstep(0.04, 0.15, r);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
