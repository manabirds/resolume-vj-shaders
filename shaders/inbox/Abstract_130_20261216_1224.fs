/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlFactor", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "colorB", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Swirling vortex coordinate warp
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  a += sin(r * swirlFactor - t) * 1.2;
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Seamless circular time mapping for multi-octave domain warping
  vec2 cTime = vec2(cos(t), sin(t));

  vec2 q = vec2(
    sin(p.x * 3.0 + cTime.x * 1.2 + p.y * 2.0),
    cos(p.y * 3.0 + cTime.y * 1.2 + p.x * 2.0)
  );

  vec2 warp = vec2(
    sin(q.x * 4.0 + p.x * 2.0 - cTime.y),
    cos(q.y * 4.0 + p.y * 2.0 + cTime.x)
  );

  float fluidPattern = sin(warp.x * 3.0 + warp.y * 3.0 + beat * 0.8);
  fluidPattern = fluidPattern * 0.5 + 0.5;
  fluidPattern = pow(fluidPattern, contrast);

  // Rich neon gradient pairing
  vec3 col = mix(colorA.rgb, colorB.rgb, fluidPattern);
  col += vec3(0.9, 0.8, 0.1) * pow(fluidPattern, 4.0) * 0.8; // Radiant caustics

  // Dark vignette background falloff
  col *= smoothstep(1.4, 0.3, r) * colorSaturation;
  col = col / (1.0 + col * 0.4);

  gl_FragColor = vec4(col, 1.0);
}
