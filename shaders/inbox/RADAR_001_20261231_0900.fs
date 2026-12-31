/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A tilted tactical phosphor wedge rotates cleanly around an off-center reticle across fine concentric range rings, igniting scattered target blips that decay smoothly into darkness.",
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
  uv += vec2(0.1, -0.05);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float rot = loopProgress * 6.2831853;
  
  float ringVal = abs(fract(r * uRings - 0.5) - 0.5) / fwidth(r * uRings);
  float rings = clamp(1.0 - ringVal, 0.0, 1.0) * step(r, 0.48);
  
  float diff = mod(theta - rot, 6.2831853);
  float sweep = exp(-uSweepFade * diff);
  
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * sweep * 1.2;
  col += vec3(0.0, 0.4, 0.6) * rings * 0.5;
  
  for (int i = 0; i < 8; i++) {
    if (float(i) < uBlipCount) {
      float seed = float(i) + 1.0;
      float blipAngle = fract(sin(seed * 12.9898) * 43758.5453) * 6.2831853;
      float blipDist = 0.1 + 0.3 * fract(sin(seed * 78.233) * 43758.5453);
      vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipDist;
      float d = length(uv - blipPos);
      float blipTime = mod(loopProgress + seed * 0.12, 1.0);
      float flash = step(abs(diff - (blipAngle - rot)), 0.2) * (1.0 + 2.0 * audioBoost);
      float blip = smoothstep(0.02, 0.0, d) * flash;
      col += vec3(1.0, 1.0, 1.0) * blip * 2.0;
    }
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
