/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vertical rows of luminescent rods execute interleaved phase-shifted telescoping extensions against a pitch-black void.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 12.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.3,
      "MAX": 1.4
    },
    {
      "NAME": "uStrobe",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  int maxBars = 12;
  for (int i = 0; i < 12; i++) {
    if (float(i) >= uBarCount) continue;
    float fi = float(i);
    float xPos = (fi - uBarCount * 0.5 + 0.5) * 0.08 * uSpread;
    float phase = t + fi * 0.52359878;
    float yLen = 0.3 + 0.2 * sin(phase);
    float d = abs(p.x - xPos);
    float barMask = smoothstep(0.012, 0.0, d) * smoothstep(yLen, yLen - 0.05, abs(p.y));
    
    float strobePulse = step(0.5, sin(t * 8.0 + fi)) * uStrobe;
    float intensity = (1.0 + strobePulse * 2.0 + audioBoost * 2.5);
    
    vec3 barCol = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.6, 0.1), mod(fi * 0.3, 1.0));
    col += barCol * barMask * intensity * (1.2 - abs(p.x) * 0.5);
  }
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
