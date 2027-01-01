/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A single unbroken Hilbert space-filling fractal path folds sharply across grid quadrants as high-velocity luminous pulses sprint along exact curve arc-lengths against pure blackness.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uOrder",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 2.0,
      "MAX": 5.0
    },
    {
      "NAME": "uPulseCount",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.03
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  if (max(abs(uv.x), abs(uv.y)) > 0.95) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float t = mod(TIME * uSpeed, 8.0);
  float audioBoost = shapeAudio(uAudioLow) * 1.5;
  
  vec2 p = uv * 0.5 + 0.5;
  float d = 0.0;
  float accumDist = 0.0;
  
  for (int i = 0; i < 4; i++) {
    if (float(i) >= uOrder) continue;
    vec2 q = step(0.5, p);
    p = fract(p * 2.0);
    if (q.x == 0.0) {
      if (q.y == 0.0) p = p.yx;
      else p = vec2(1.0 - p.y, 1.0 - p.x);
    }
    accumDist += q.x * 0.25 + q.y * 0.5;
  }
  
  float lineDist = abs(p.x - 0.5) + abs(p.y - 0.5);
  float trace = smoothstep(uLineWidth, 0.0, lineDist);
  
  float pulse = fract(accumDist * uPulseCount - t * 0.5);
  float packet = smoothstep(0.8, 1.0, pulse) * (1.0 + audioBoost);
  
  vec3 col = vec3(0.0);
  vec3 pathCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.8, 0.2, 1.0), accumDist);
  
  col += pathCol * trace * uGlow;
  col += vec3(0.9, 0.95, 1.0) * packet * trace * 2.0;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, luma);
  
  gl_FragColor = vec4(col, alpha);
}
