/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Infinite Polygonal Mandala Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "mandalaSlices", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryNeon", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "secondaryNeon", "TYPE": "color", "DEFAULT": [0.75, 0.1, 1.0, 1.0] }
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
  if (r < 0.001) r = 0.001;

  float a = atan(uv.y, uv.x);
  float seg = 6.2831853 / mandalaSlices;
  a = abs(mod(a, seg) - seg * 0.5);

  float tLoop = fract(TIME * speed * 0.125 + phase * 0.25);
  float z = (1.0 / r) + tLoop * tunnelDepth;

  vec2 mUV = vec2(cos(a), sin(a)) * r;
  float rings = abs(sin(z * 3.14159265 + sin(a * 4.0)));
  float spokes = abs(sin(a * mandalaSlices * 0.5));
  float wire = 0.02 / (rings * spokes + 0.015);

  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.6;
  vec3 glowCol = mix(primaryNeon.rgb, secondaryNeon.rgb, 0.5 + 0.5 * sin(z * 0.8));

  vec3 col = glowCol * wire * wireGlow * (0.8 + pulse);
  col += secondaryNeon.rgb * (0.015 / (r + 0.04)) * (1.0 + audioMed * 0.5);
  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
