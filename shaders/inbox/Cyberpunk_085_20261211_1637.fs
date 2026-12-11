/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed Mainstage EDM Neon Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "bloomPower", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "rotationRate", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "colorMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.7, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < 0.001) r = 0.001;

  float tLoop = fract(TIME * speed * 0.125 + phase * 0.25);
  float z = (1.0 / r) + tLoop * 4.0;
  float zIndex = floor(z);
  float zFract = fract(z);

  float rotAngle = tLoop * 6.2831853 * rotationRate + zIndex * 0.26;
  float ca = cos(rotAngle), sa = sin(rotAngle);
  vec2 rotUV = mat2(ca, -sa, sa, ca) * uv;

  float hD = hexDist(rotUV * (1.0 / (r * 1.8)));
  float gateLine = abs(hD - 0.75);
  float edge = 0.025 / (gateLine + 0.015);

  float sliceZ = smoothstep(0.08, 0.0, abs(zFract - 0.5));
  vec3 gateCol = (mod(zIndex, 2.0) < 1.0) ? colorCyan.rgb : colorMagenta.rgb;

  float laserBeam = 0.004 / (abs(abs(uv.x) - abs(uv.y)) + 0.01);
  vec3 col = gateCol * edge * sliceZ * bloomPower * 1.4;
  col += colorMagenta.rgb * laserBeam * 0.8 * (1.0 + audioBass * 0.6);
  col += gateCol * (0.015 / (r + 0.08)) * (1.0 + audioMed * 0.5);

  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
