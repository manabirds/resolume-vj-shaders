/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Spiraling heptagonal mirror frames twist progressively deeper down an off-axis neon vortex, flashing crisp chromatic rim echoes around a wide pitch-black perimeter.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 7.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdRegularPoly(vec2 p, float r, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / n;
  return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  vec2 center = vec2(0.08 * sin(loopT * 6.2831853), 0.05 * cos(loopT * 6.2831853));
  vec2 p = uv - center;
  vec3 col = vec3(0.0);
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float prog = fract(fi / 12.0 - loopT * 2.0);
    float depth = exp(-prog * 3.5) * (1.0 + 0.35 * audioKick);
    float rot = fi * uTwist + loopT * 3.14159265;
    float c = cos(rot), s = sin(rot);
    vec2 rp = mat2(c, -s, s, c) * p;
    float d = abs(sdRegularPoly(rp, depth * 0.75, uSides));
    float w = uFrameWidth * (1.0 + depth * 0.8);
    float aa = max(fwidth(d), 0.001);
    float edge = smoothstep(w + aa, w, d) + 0.18 * exp(-d / (w * 3.5));
    vec3 cCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.85, 0.2, 1.0), fract(fi * 0.18 + loopT));
    cCol = mix(cCol, vec3(1.0), smoothstep(w * 0.4 + aa, w * 0.4, d));
    col += cCol * edge * depth;
  }
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
