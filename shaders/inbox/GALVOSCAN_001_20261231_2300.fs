/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis galvanometer mirrors trace sharp geometric wing vectors with bright white thermal vertex dots.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapeAudio(uAudioLow) * uAudioGain;
  
  vec2 p = uv * uSpread;
  p.x = abs(p.x);
  
  vec2 a = vec2(0.0, 0.0);
  vec2 b = vec2(0.5 + 0.1 * sin(t), 0.8 + bass * 0.2);
  vec2 c = vec2(0.8, 0.2);
  
  float dwell;
  float d1 = sdSegmentDwell(p, a, b, dwell);
  float d2 = sdSegmentDwell(p, b, c, dwell);
  float d3 = sdSegmentDwell(p, c, a, dwell);
  float d = min(min(d1, d2), d3);
  
  float line = 0.003 / (d + 0.001) * uGlow;
  float thermal = dwell * uDwell;
  
  vec3 col = vec3(0.0, 0.8, 1.0) * line + vec3(1.0, 0.9, 0.8) * thermal;
  col = acesApprox(col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
