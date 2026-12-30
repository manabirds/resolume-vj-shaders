/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged high-voltage arcs erupt sporadically from peripheral glass-sphere electrodes across pitch-black space, branching through erratic dipole channels that flare bright blue-white at anchor tips.",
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float sparkZap = shapeAudio(uAudioHigh) * 2.0 + shapeAudio(audioHigh) * 1.5;

  vec3 col = vec3(0.0);
  float core = exp(-r * 32.0) * (1.8 + sparkZap * 2.0);
  col += vec3(0.9, 0.95, 1.0) * core;

  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) continue;
    float fi = float(i);
    float arcAngle = fi * (6.2831853 / uArcCount) + 0.3 * sin(t * 2.0 + fi * 2.7);
    float jitter = sin(r * 22.0 - t * 12.0 + fi * 4.3) * 0.12 * uTurbulence;
    jitter += sin(r * 45.0 + t * 18.0) * 0.05 * uTurbulence;
    float targetAngle = arcAngle + jitter;
    float diffAngle = abs(mod(theta - targetAngle + 3.14159265359, 6.2831853) - 3.14159265359);
    float arcD = diffAngle * r;
    float arcGlow = exp(-arcD * 80.0);
    arcGlow *= smoothstep(0.02, 0.1, r) * smoothstep(uRadius, uRadius * 0.75, r);
    vec3 arcCol = mix(vec3(0.2, 0.5, 1.0), vec3(0.85, 0.95, 1.0), arcGlow * 1.4);
    col += arcCol * arcGlow * (1.0 + sparkZap * 1.5);
  }

  float glassRim = exp(-abs(r - uRadius) * 45.0) * 0.5;
  col += vec3(0.1, 0.4, 0.8) * glassRim;
  col *= smoothstep(uRadius + 0.05, uRadius * 0.9, r);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(1.0));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
