/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Standing Wave Harmonic Strings [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  float kLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float kMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float kHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  float xNorm = clamp(uv.x + 0.5, 0.0, 1.0);
  float fixedEndEnvelope = sin(3.14159265 * xNorm);

  vec3 col = vec3(0.0);
  int activeCount = int(uStrings);

  for (int i = 0; i < 16; i++) {
    if (i >= activeCount) break;
    float fi = float(i);
    float ratio = fi / max(uStrings - 1.0, 1.0);
    float baseY = (ratio - 0.5) * 0.75;
    
    float bandReact = mix(kLow, mix(kMid, kHigh, step(0.35, ratio)), step(0.7, ratio));
    float mode = 1.0 + floor(mod(fi, uHarmonics) + 1.0);
    float freq = mode * 3.14159265;
    float disp = sin(freq * xNorm) * sin(t * (1.0 + fi * 0.15)) * uAmplitude * (1.0 + bandReact * 2.8) * fixedEndEnvelope;

    float dist = abs(uv.y - (baseY + disp));
    float fw = max(fwidth(dist), 0.001);
    float core = smoothstep(fw * 1.5, 0.0, dist);
    float glow = exp(-dist * 90.0) * 0.65;

    vec3 sCol = mix(vec3(0.0, 0.85, 1.0), vec3(0.75, 0.15, 1.0), ratio);
    col += (sCol * (core + glow) + vec3(core * 0.7)) * (1.0 + bandReact * 1.5);
  }

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
