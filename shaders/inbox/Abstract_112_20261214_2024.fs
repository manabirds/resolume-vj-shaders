/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Domain-Warped Neon Plasma Vortex Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "colorFlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.4, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 pal(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 rotLoop = vec2(cos(t), sin(t));

  float twist = ang + vortexTwist * exp(-r * 1.5) + (phase * 0.25);
  vec2 p = vec2(cos(twist), sin(twist)) * r * warpScale;

  // Seamless closed-loop domain warping using trigonometric circles
  vec2 q = vec2(
    sin(p.x + rotLoop.x * 1.2 + 0.3 * audioBass),
    cos(p.y + rotLoop.y * 1.2 + 0.3 * audioMed)
  );

  vec2 warped = vec2(
    sin(q.x * 2.2 + p.y + rotLoop.y * 0.8),
    cos(q.y * 2.2 + p.x + rotLoop.x * 0.8)
  );

  float field = 0.5 + 0.5 * sin(dot(p, warped) * 1.5 + t);
  field += 0.25 * sin(warped.x * 5.0 - t * 2.0) * cos(warped.y * 5.0 + t);
  field += 0.2 * (audioBass * sin(r * 12.0 - t * 3.0));

  // Color palette assignment: vibrant deep blues, rich magentas, lime, and cyan
  vec3 col = pal(
    field * colorFlow + r * 0.4 + hueShift,
    vec3(0.5, 0.5, 0.5),
    vec3(0.5 * saturation, 0.5 * saturation, 0.5 * saturation),
    vec3(1.0, 1.0, 1.0),
    vec3(0.05, 0.33, 0.67)
  );

  // Subtle center vignetting to leave breathing room for foreground logos
  col *= smoothstep(0.0, 0.25, r) * 0.6 + 0.4;
  col = clamp(col, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
