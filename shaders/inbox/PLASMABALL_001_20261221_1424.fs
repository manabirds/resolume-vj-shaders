/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial plasma ball with jagged electric discharge arcs.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  return fract(2.0 * p * p);
}

float ridgeNoise(float x) {
  float i = floor(x);
  float f = fract(x);
  float u = f * f * (3.0 - 2.0 * f);
  float val = mix(hash11(i), hash11(i + 1.0), u);
  return 1.0 - 2.0 * abs(val - 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float hi = shapeAudio(uAudioHigh) * 2.0;
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  vec3 col = vec3(0.0);
  const int MAX_ARCS = 10;
  for (int i = 0; i < MAX_ARCS; i++) {
    if (float(i) >= uArcCount) break;
    float fi = float(i);
    float arcAngle = fi * (6.2831853 / uArcCount) + sin(t + fi) * 0.2;
    
    float disp = ridgeNoise(r * 18.0 * uTurbulence - t * 4.0 + fi * 5.0) * 0.12 * (1.0 + hi);
    float diffTh = mod(abs(th - arcAngle + disp), 6.2831853);
    if (diffTh > 3.14159265) diffTh = 6.2831853 - diffTh;
    float arcDist = diffTh * r;

    float glow = 0.0018 / max(arcDist * arcDist + 0.00015, 1e-5);
    vec3 arcCol = mix(vec3(0.1, 0.6, 1.0), vec3(0.8, 0.2, 1.0), mod(fi * 0.3, 1.0));
    col += arcCol * glow;
  }

  float core = 0.003 / max(r * r * 4.0 + 0.001, 1e-5);
  col += vec3(0.9, 0.95, 1.0) * core;

  float boundFalloff = smoothstep(uRadius, uRadius * 0.6, r);
  col *= boundFalloff;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
