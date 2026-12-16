/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < 0.015) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float bass = (audioBass > 0.001) ? audioBass : pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float z = (1.0 / r) * 0.45 + loopProgress * 4.0;
  
  vec2 p = (uv / r) * hexDist(uv / r);
  float cellZ = fract(z * tunnelDensity);
  float gateD = abs(cellZ - 0.5) * 2.0;
  
  float beam = (0.018 * glowWidth) / (abs(gateD - 0.95) + 0.04);
  float rays = pow(max(0.0, cos(atan(uv.y, uv.x) * 6.0)), 8.0) * laserFlare;
  
  vec3 colCyan = hsv2rgb(vec3(fract(0.52 + hueShift), 0.9, 1.0)) * laserColor.rgb;
  vec3 colMag = hsv2rgb(vec3(fract(0.88 + hueShift), 0.95, 1.0));
  vec3 gateColor = mix(colCyan, colMag, sin(z * 1.5) * 0.5 + 0.5);
  
  vec3 col = gateColor * beam * (1.0 + bass * 1.2);
  col += colMag * rays * (0.04 / (r + 0.05));
  col *= smoothstep(0.02, 0.12, r);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
