/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-axis laser wings sweep sharp geometric segments across the frame, accentuating vertices with blinding dwell points.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
  return length(pa - ba * h);
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 pA = vec2(0.1, -0.4);
  vec2 pB = vec2(0.5 * uSpread, 0.2 + 0.1 * sin(t));
  vec2 pC = vec2(0.2, 0.5);
  float dwell = 0.0;
  float d1 = sdSegmentDwell(uv, pA, pB, dwell);
  float d2 = sdSegmentDwell(uv, pB, pC, dwell);
  float d = min(d1, d2);
  float lineMask = smoothstep(0.015, 0.0, d);
  vec3 col = vec3(0.0, 0.9, 1.0) * lineMask * uGlow;
  col += vec3(1.0, 1.0, 1.0) * dwell * uDwell * (1.0 + uAudioGain);
  col = acesApprox(col);
  float alpha = layer3Alpha(col, 0.02, 0.08);
  gl_FragColor = vec4(col, alpha);
}
