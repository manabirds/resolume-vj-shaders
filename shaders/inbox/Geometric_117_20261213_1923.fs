/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "mandalaSymmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "depthRings", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mandalaColor", "TYPE": "color", "DEFAULT": [0.95, 0.3, 0.85, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.25;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscopic polar folding
  float symSector = 6.2831853 / mandalaSymmetry;
  a = abs(mod(a + tLoop * 0.2, symSector) - symSector * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Nested polygonal sacred geometry
  vec3 accumColor = vec3(0.0);
  for (float i = 1.0; i <= 8.0; i += 1.0) {
    if (i > depthRings) break;
    float ringR = i * 0.09 + beat * 0.05;
    float twist = sin(tLoop + i * 0.8) * twistAmount;
    vec2 pr = vec2(p.x * cos(twist) - p.y * sin(twist), p.x * sin(twist) + p.y * cos(twist));

    // Regular polygon edge SDF approximation
    float dPoly = abs(length(pr) - ringR);
    float dFacet = abs(pr.x * 0.866 + pr.y * 0.5 - ringR);
    float d = min(dPoly, dFacet);

    float ringGlow = (0.0035 / (d + 0.007)) * wireGlow;
    vec3 c = hsv2rgb(vec3(fract(hueShift + i * 0.12 + tLoop * 0.1), 0.8, 1.0));
    accumColor += c * ringGlow * (1.0 / (i * 0.4 + 0.6));
  }

  // Central sacred seed
  float centerGlow = 0.015 / (r + 0.02) * wireGlow;
  accumColor += mandalaColor.rgb * centerGlow * 0.5;

  // Subtle dark-space contrast compression
  accumColor = accumColor / (1.0 + accumColor * 0.4);
  gl_FragColor = vec4(clamp(accumColor, 0.0, 1.0), 1.0);
}
