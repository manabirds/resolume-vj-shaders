/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep beam with concentric range rings and target blips on pitch-black background.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.5
    },
    {
      "NAME": "uRings",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uSweepFade",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uBlipCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 0.0,
      "MAX": 8.0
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float ring = abs(sin(r * uRings * 6.2831853));
  ring = smoothstep(0.92, 1.0, ring);
  
  float angleDiff = mod(theta - t, 6.2831853);
  float sweep = exp(-uSweepFade * angleDiff);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * ring * 0.5 + vec3(0.1, 1.0, 0.8) * sweep;
  
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  for(int i = 0; i < 8; i++) {
    if (float(i) < uBlipCount) {
      float fI = float(i);
      float blipAngle = fract(sin(fI * 12.9898) * 43758.5453) * 6.2831853;
      float blipDist = 0.2 + fract(sin(fI * 78.233) * 43758.5453) * 0.6;
      vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipDist;
      float d = length(uv - blipPos);
      float blip = smoothstep(0.03, 0.005, d) * step(abs(angleDiff - (blipAngle - t)), 0.3);
      col += vec3(1.0, 1.0, 1.0) * blip * (1.0 + audioBoost * 2.0);
    }
  }
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
