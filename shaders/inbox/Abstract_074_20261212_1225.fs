/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-saturation psychedelic neon plasma vortex with multi-layered domain warping.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpDetail", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "contrastBoost", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonA", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.75, 1.0] },
    { "NAME": "neonB", "TYPE": "color", "DEFAULT": [0.95, 0.05, 0.9, 1.0] }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float bassSwell = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.5 + 0.1);

  float r = length(uv);
  float phi = atan(uv.y, uv.x);

  // Vortex spiral coordinate domain warping
  float twist = phi + swirlDensity / (r + 0.35) + sin(t);
  vec2 warpP = vec2(cos(twist), sin(twist)) * (r + bassSwell * 0.15);

  float f = sin(warpP.x * 5.0 + t) + sin(warpP.y * 4.0 - t * 0.8);
  f += 0.5 * sin((warpP.x + warpP.y) * 6.0 * warpDetail + t * 1.4);
  f += 0.25 * sin(length(warpP) * 12.0 - t * 2.0);

  // Multi-tier iridescent color mapping
  float colorIndex = f * 0.35 + r * 0.8 + hueShift + audioMed * 0.2;
  vec3 dynamicPal = palette(colorIndex, vec3(0.5, 0.5, 0.5), vec3(0.5, 0.5, 0.5), vec3(1.0, 1.0, 1.0), vec3(0.1, 0.45, 0.8));
  vec3 tintBlend = mix(neonA.rgb, neonB.rgb, 0.5 + 0.5 * sin(twist * 2.0 + t));

  vec3 col = mix(dynamicPal, tintBlend, 0.45) * (0.8 + 0.6 * f);
  col = pow(max(col, vec3(0.0)), vec3(contrastBoost));

  // Glowing vortex eye flare
  col += neonA.rgb * (0.015 / (r + 0.05)) * (1.0 + bassSwell * 1.5);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
