/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.1, 0.6, 1.0] },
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
  float r = length(uv) + 0.0001;
  float a = atan(uv.y, uv.x);

  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  // Symmetrical folding
  float sector = 6.2831853 / symmetry;
  float foldedA = abs(mod(a + t * 0.25, sector) - sector * 0.5);

  // Seamless infinite tunnel depth coordinate
  float z = fract((tunnelDepth / r) + (t / 6.2831853) * 2.0);
  vec2 p = vec2(foldedA * r, z);

  // Sacred geometry intersecting rings
  float pattern = abs(sin(p.x * 24.0 + sin(p.y * 12.0)));
  float rings = abs(sin(z * 31.4159265 + beat * 2.0));
  float web = smoothstep(0.12, 0.01, pattern * rings);

  // Foreground central emblem
  float dHex = abs(r * cos(mod(a + 3.14159 / symmetry, sector) - sector * 0.5) - 0.25 - beat * 0.05);
  float emblem = smoothstep(0.015, 0.0, dHex);

  vec3 col = mix(primaryColor.rgb, secondaryColor.rgb, sin(z * 6.2831853 + t) * 0.5 + 0.5);
  col = col * (web * 1.3 + emblem * 1.5) * glowIntensity;
  col += vec3(0.1, 0.2, 0.4) * exp(-r * 3.0);

  if (hueShift > 0.001) {
    col = hsv2rgb(vec3(fract(hueShift + z * 0.4), 0.8, max(col.r, max(col.g, col.b))));
  }

  gl_FragColor = vec4(col, 1.0);
}
