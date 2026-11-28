/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Op-Art kinetic moire interference background for Layer 2",
  "CREDIT": "VJ Shader Studio",
  "CATEGORIES": ["Generator", "Op-Art"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 48.0 },
    { "NAME": "moireAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.57 },
    { "NAME": "warpAmp", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "centerCalm", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#ifdef GL_ES
precision mediump float;
#endif

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t, float shift) {
  vec3 a = vec3(0.28, 0.31, 0.38);
  vec3 b = vec3(0.26, 0.27, 0.32);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.22, 0.48) + vec3(shift);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  float r = length(uv);

  vec2 lissajous = vec2(sin(t * 0.43), cos(t * 0.31)) * 0.25 * warpAmp;
  vec2 p1 = rot2(t * 0.14) * (uv + lissajous * 0.35);
  vec2 p2 = rot2(-t * 0.11 + moireAngle) * (uv - lissajous * 0.35);

  float wave1 = sin(p1.x * density + sin(p1.y * 3.5 + t * 0.8) * warpAmp * 2.2);
  float wave2 = sin(p2.x * density * 1.04 + cos(p2.y * 3.2 - t * 0.7) * warpAmp * 2.2);

  float ringFreq = density * 0.65;
  float pendulum = sin(r * ringFreq - t * 1.1 + sin(atan(uv.y, uv.x) * 4.0 + t * 0.5) * warpAmp);

  float moire = (wave1 * wave2) * 0.5 + 0.5;
  float field = mix(moire, pendulum * 0.5 + 0.5, 0.32);
  float stripes = smoothstep(0.18, 0.82, field);

  float breath = 0.85 + 0.15 * sin(t * 0.9);
  float energy = mix(0.65, 1.18, pulse) * breath;

  vec3 baseCol = palette(field * 0.75 + r * 0.22 - t * 0.05, hueShift);
  vec3 col = baseCol * (0.28 + 0.78 * stripes) * energy;

  float calmMask = mix(1.0 - centerCalm * 0.62, 1.0, smoothstep(0.12, 0.85, r));
  col *= calmMask;
  col *= 1.0 - smoothstep(0.65, 1.45, r) * 0.35;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
