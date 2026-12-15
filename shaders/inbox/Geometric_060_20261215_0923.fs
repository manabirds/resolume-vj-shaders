/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv) + 1e-4;
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatBoost = 1.0 + 0.35 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.4;

  // Kaleidoscopic angular folding
  float sector = 6.2831853 / symmetry;
  float ma = mod(a + tLoop * 0.5, sector) - 0.5 * sector;
  ma = abs(ma);

  // Infinite tunnel depth mapped onto logarithmic radius with seamless loop wrap
  float z = (1.0 / r) * tunnelDepth + (mod(TIME * speed, 8.0) / 8.0) * 4.0;
  float zGrid = fract(z);
  float ringPulse = smoothstep(0.06, 0.0, abs(zGrid - 0.5));

  // Sacred geometry concentric polygonal lattices
  float polyR = r * cos(sector * 0.5) / cos(ma - sector * 0.5);
  float polyLines = smoothstep(0.04, 0.0, abs(fract(polyR * ringDensity - tLoop * 0.3) - 0.5) * 0.5);
  float starRays = smoothstep(0.02, 0.0, abs(sin(ma * symmetry * 1.5 + z * 3.1415926)) * 0.15);

  // Core sacred flower petals in center
  float petal = smoothstep(0.02, 0.0, abs(r - 0.22 - 0.08 * cos(a * symmetry + tLoop)));

  float beams = (polyLines * 1.2 + ringPulse * 1.0 + starRays * 0.8 + petal * 1.5) * beatBoost;
  beams *= smoothstep(0.03, 0.12, r); // Center clean opening

  vec3 baseCol = hsv2rgb(vec3(fract(hueShift + z * 0.08 + a * 0.1), 0.85, 1.0));
  baseCol = mix(primaryColor.rgb, baseCol, 0.65);
  vec3 col = baseCol * beams * glowIntensity;

  // Soft highlight compression & negative space preservation
  col = col / (1.0 + col * 0.3);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
