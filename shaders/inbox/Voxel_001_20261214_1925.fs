/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cubeScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float bass = (audioBass * 0.4) + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;
  
  // Isometric projection coordinates
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * cubeScale * 0.5;
  vec2 gId = floor(iso);
  vec2 gF = fract(iso);
  
  // Hexagonal/isometric cell split
  float d1 = gF.x;
  float d2 = gF.y;
  float face = 0.0;
  vec2 localUV = gF - 0.5;
  
  if (d1 > d2) {
    face = (d1 + d2 > 1.0) ? 1.0 : 2.0;
  } else {
    face = (d1 + d2 > 1.0) ? 3.0 : 0.0;
  }
  
  // Seamless wave motion across cubes
  vec2 center = gId;
  float dist = length(center) * 0.2;
  float wave = sin(dist - t + sin(center.x * 0.4 + cos(t))) * cos(center.y * 0.3 + sin(t));
  wave += bass * sin(dist * 2.0 - t * 2.0);
  
  // Face shading
  float shade = 0.2;
  if (face == 0.0) shade = 0.95; // Top
  else if (face == 1.0) shade = 0.55; // Right
  else if (face == 2.0) shade = 0.35; // Left
  else shade = 0.75;
  
  shade *= clamp(0.7 + wave * waveHeight * 0.5, 0.2, 1.3);
  
  // Crisp isometric wireframe edges
  float edge = smoothstep(0.06, 0.0, abs(gF.x - 0.5)) + smoothstep(0.06, 0.0, abs(gF.y - 0.5));
  edge += smoothstep(0.06, 0.0, abs(gF.x - gF.y));
  edge = clamp(edge * edgeGlow, 0.0, 1.5);
  
  // Color mix
  vec3 baseCol = mix(primaryColor.rgb, accentColor.rgb, clamp(wave * 0.5 + 0.5, 0.0, 1.0));
  vec3 finalCol = baseCol * shade * 0.6;
  finalCol += mix(accentColor.rgb, vec3(1.0), 0.5) * edge * (0.8 + bass * 0.6);
  
  // Hue shift
  vec3 hsv = vec3(fract(hueShift + wave * 0.1), 0.8, 1.0);
  finalCol = mix(finalCol, finalCol * hsv2rgb(hsv), 0.5);
  
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
