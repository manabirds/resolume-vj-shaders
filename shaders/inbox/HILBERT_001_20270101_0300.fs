/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A continuous luminous Hilbert space-filling fractal curve traces a recursive path across the display while glowing energy pulses race along its length.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float beat = shapeAudio(audioBass);
  
  uv *= uScale;
  vec2 p = uv + 0.5;
  
  float d = 0.0;
  vec2 cur = p;
  int order = int(uOrder);
  
  for (int i = 0; i < 5; i++) {
    if (i >= order) break;
    cur *= 2.0;
    vec2 q = floor(cur);
    cur = fract(cur);
    if (q.x == 1.0) {
      cur.x = 1.0 - cur.x;
      cur = vec2(1.0) - cur.yx;
    } else if (q.y == 1.0) {
      cur = cur.yx;
    }
    d += (q.x + q.y * 2.0) / pow(4.0, float(i + 1));
  }
  
  float distToLine = length(fract(cur * 4.0) - 0.5);
  float line = smoothstep(uLineWidth, 0.0, distToLine);
  
  float pulse = fract(d * uPulseCount - t * 2.0);
  float pulseGlow = smoothstep(0.8, 1.0, sin(pulse * 6.2831853));
  
  vec3 col = vec3(0.0, 0.7, 0.9) * line * (1.0 + uGlow);
  col += vec3(1.0, 1.0, 1.0) * pulseGlow * line * (1.0 + beat * 2.0);
  
  col = acesApprox(col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
