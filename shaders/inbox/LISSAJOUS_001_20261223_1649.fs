/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with smooth afterglow trails.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

vec2 lissajous(float t, float delta, float a, float b) {
  return vec2(sin(a * t + delta), sin(b * t)) * 0.42;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float midKick = shapeAudio(max(uAudioMid, audioMed));
  
  vec3 col = vec3(0.0);
  float phaseOffsets[3];
  phaseOffsets[0] = 0.0;
  phaseOffsets[1] = -0.15;
  phaseOffsets[2] = -0.30;
  
  vec3 colors[3];
  colors[0] = vec3(1.0, 1.0, 1.0);
  colors[1] = vec3(0.0, 0.9, 0.8);
  colors[2] = vec3(0.2, 0.5, 1.0);
  
  for (int k = 0; k < 3; k++) {
    float pDelta = loop + phaseOffsets[k];
    vec2 prev = lissajous(0.0, pDelta, uFreqA, uFreqB);
    float minDist = 1e5;
    
    for (int i = 1; i <= 48; i++) {
      float t = float(i) * (6.2831853 / 48.0);
      vec2 curr = lissajous(t, pDelta, uFreqA, uFreqB);
      minDist = min(minDist, sdSeg(uv, prev, curr));
      prev = curr;
    }
    
    float w = (uGlow * (1.0 + 1.2 * midKick)) / (minDist * minDist * 45.0 + uGlow);
    col += colors[k] * w * (1.0 - float(k) * 0.28);
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
