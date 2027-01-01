/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hundreds of subtly curving optical fiber strands fan radially outward from a clean circular safe-zone collar, carrying pinpoint light packets that bloom into crisp sparks near outer tips.",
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
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.65
    },
    {
      "NAME": "uFiberCount",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 16.0,
      "MAX": 64.0
    },
    {
      "NAME": "uTipCurl",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 4.0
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
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float t = mod(TIME * uSpeed, 8.0);
  float audioBoost = shapeAudio(uAudioLow) * 1.5;
  
  float sector = th * uFiberCount * 0.15915;
  float sectorId = floor(sector);
  float sectorFrac = fract(sector) - 0.5;
  
  float strandCurve = sectorFrac + 0.2 * sin(r * uTipCurl + t + sectorId);
  float strandDist = abs(strandCurve) / max(fwidth(strandCurve), 1e-4);
  float strandIntensity = smoothstep(0.4, 0.0, strandDist) * smoothstep(uCenterGap, uCenterGap + 0.1, r);
  
  float pulsePos = fract(r * 2.0 - t * uPulseRate + sectorId * 0.12);
  float pulse = smoothstep(0.8, 1.0, pulsePos) * (1.0 + audioBoost);
  
  vec3 col = vec3(0.0);
  vec3 baseCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.2, 1.0, 0.6), fract(sectorId * 0.35));
  
  col += baseCol * strandIntensity * uGlow;
  col += vec3(0.9, 0.95, 1.0) * pulse * strandIntensity;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, luma);
  
  gl_FragColor = vec4(col, alpha);
}
