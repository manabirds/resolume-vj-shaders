/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Kaleidoscopic Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(audioLow, 0.0, 1.0), 2.5);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float sym = floor(symmetry);
  float sector = 6.2831853 / sym;
  a = abs(mod(a + sector * 0.5, sector) - sector * 0.5);

  vec2 p = vec2(cos(a), sin(a)) * r;
  float z = (1.0 / max(r, 0.02)) * tunnelDepth + t * 0.5;
  float cellZ = mod(z, 1.0) - 0.5;

  float ring = abs(sin(z * 3.1415));
  float poly = abs(p.x * 2.0 - 0.25 * ring);
  float shape = min(ring, poly);

  float line = smoothstep(0.08, 0.0, shape);
  float glow = exp(-shape * 12.0) * glowGain;

  vec3 col = palette(z * 0.15 + t * 0.1) * (line + glow);
  col += vec3(1.0, 0.8, 0.4) * exp(-r * 8.0) * (2.0 + kick * 3.0);
  col *= smoothstep(0.01, 0.1, r);

  gl_FragColor = vec4(col, 1.0);
}
