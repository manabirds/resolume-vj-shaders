/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "depthScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.65, 0.1, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < 0.001) { gl_FragColor = vec4(0.0); return; }
  float phi = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float cycle = tLoop * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float tunnelZ = 1.0 / (r * depthScale + 0.05) - cycle * 1.5;
  float symAngle = 6.2831853 / floor(symmetry);
  float aMod = mod(phi + cycle * 0.5 + sin(tunnelZ * 0.4) * 0.3, symAngle) - 0.5 * symAngle;
  vec2 polarUV = vec2(aMod * r, fract(tunnelZ));

  float ring = abs(sin(tunnelZ * 3.14159265 + beatPulse * 0.8));
  float spokes = abs(sin(aMod * symmetry * 2.0));
  float sacredDiamond = abs(spokes - ring);

  float lineW = (0.015 + 0.01 * beatPulse) / (r * 1.2 + 0.1);
  float edge = smoothstep(lineW, 0.0, sacredDiamond);
  float innerGlow = exp(-r * 3.2) * (1.2 + beatPulse * 1.5);

  vec3 c1 = primaryColor.rgb;
  vec3 c2 = accentColor.rgb;
  vec3 baseCol = mix(c1, c2, 0.5 + 0.5 * sin(tunnelZ * 2.0 + cycle));
  baseCol = hsv2rgb(vec3(fract(hueShift + tunnelZ * 0.08), 0.85, 1.0));

  vec3 col = baseCol * edge * 2.5 * glowIntensity;
  col += c1 * innerGlow * glowIntensity * 0.8;
  col += c2 * exp(-abs(sacredDiamond) * 20.0) * glowIntensity * 0.6;

  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
