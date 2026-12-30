/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing optical fiber strands radiate outward from a pitch-black logo safe zone, punctuated by pinpoint sparks.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.7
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
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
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
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  uv /= uScale;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 aqua = vec3(0.1, 1.0, 0.7);
  vec3 white = vec3(1.0);
  
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  if (r > uCenterGap) {
    float fiberAngle = (a + sin(r * uTipCurl - t * 2.0) * 0.2) * uFiberCount / 6.2831853;
    float fiberId = floor(fiberAngle);
    float fiberMod = abs(fract(fiberAngle) - 0.5);
    
    float fiberLine = smoothstep(0.4, 0.0, fiberMod) / max(r, 0.1);
    
    float pulse = sin(r * 15.0 - t * uPulseRate * 5.0 + fiberId);
    float spark = step(0.85, sin(r * 40.0 - t * 10.0 + fiberId * 3.0));
    
    vec3 fiberCol = mix(cyan, aqua, fract(fiberId * 0.12));
    col += fiberCol * fiberLine * (0.3 + 0.7 * max(pulse, 0.0)) * uGlow;
    col += white * spark * (1.0 + audioKick * 2.0);
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, luma);
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  } else {
    alpha = 1.0;
  }
  
  gl_FragColor = vec4(col, alpha);
}
