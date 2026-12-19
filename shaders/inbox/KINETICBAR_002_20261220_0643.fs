/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mirror-symmetric kinetic stage lighting bar rig with incandescent cores, chase strobe, and cyan/amber glow.",
  "CREDIT": "VJ Local Generator (KINETICBAR)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "KINETICBAR", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(1e-5, dot(ba, ba)), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 acesFilm(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);
  float t = TIME * uSpeed;
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec3 accum = vec3(0.0);
  float count = clamp(uBarCount, 4.0, 12.0);

  for (int i = 0; i < 12; i++) {
    if (float(i) < count) {
      float fi = float(i);
      float frac = (fi + 0.5) / count;
      float xPos = (0.08 + frac * 0.78) * uSpread;
      float ySlide = sin(t * 1.85 + fi * 0.65) * 0.24;
      float tilt = sin(t * 1.15 + fi * 0.52) * 0.42;
      float halfLen = 0.16 + 0.07 * sin(t * 0.9 + fi * 1.1);

      vec2 center = vec2(xPos, ySlide);
      vec2 dir = vec2(sin(tilt), cos(tilt)) * halfLen;
      float d = sdSegment(p, center - dir, center + dir);

      // Chase strobe duty cycle + uAudioHigh instant trigger
      float chase = fract(frac - t * 0.65);
      float duty = mix(1.0, smoothstep(0.0, 0.18, sin(chase * 6.28318 * 2.0)), uStrobe);
      float trig = max(duty, hi * 1.5);

      float core = exp(-d * 95.0) * 1.5;
      float glow = exp(-d * 18.0) * 0.55;
      vec3 barTint = mix(vec3(0.05, 0.88, 1.0), vec3(1.0, 0.68, 0.14), step(0.5, fract(fi * 0.5)));
      accum += (vec3(1.0) * core + barTint * glow) * (0.25 + 1.15 * trig);
    }
  }

  vec3 col = acesFilm(accum);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float mask = smoothstep(0.02, 0.08, luma);
  col *= mask;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
