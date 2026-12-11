/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "laserThinness", "TYPE": "float", "DEFAULT": 0.006, "MIN": 0.002, "MAX": 0.02 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "mandalaColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.9, 1.0] }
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
  float tLoop = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.2 + 0.8 * audioBass);

  float r = length(uv) + 0.0001;
  float a = atan(uv.y, uv.x);

  float n = symmetry;
  float sector = 6.2831853 / n;
  float symA = mod(a + tLoop * 0.25, sector) - sector * 0.5;
  vec2 p = vec2(cos(symA), sin(symA)) * r;

  float rings = abs(sin(r * ringDensity * 3.14159 - tLoop * 2.0 + beat * 2.0));
  float lineRings = smoothstep(laserThinness, 0.0, rings);

  float petals = abs(p.y - sin(p.x * 12.0 + tLoop) * 0.04);
  float linePetals = smoothstep(laserThinness, 0.0, petals);

  float tunnelZ = mod(1.0 / (r + 0.08) + tLoop * 0.5, 1.0);
  float tunnelGrid = smoothstep(0.08, 0.0, abs(tunnelZ - 0.5));

  vec3 col = vec3(0.0);
  vec3 c1 = hsv2rgb(vec3(fract(hueShift + loopProgress), 0.85, 1.0));
  vec3 c2 = mix(laserColor.rgb, mandalaColor.rgb, 0.5 + 0.5 * sin(tLoop + r * 8.0));

  col += lineRings * c1 * 1.5 * glowIntensity;
  col += linePetals * c2 * 1.8 * glowIntensity;
  col += tunnelGrid * laserColor.rgb * (0.015 / (r + 0.02)) * 0.5;

  float centralCore = 0.004 / (r + 0.002) * (1.0 + beat * 2.0);
  col += vec3(1.0, 0.95, 0.9) * centralCore * 0.4;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
