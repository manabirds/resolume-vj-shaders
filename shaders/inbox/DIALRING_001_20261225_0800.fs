/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric HUD chronograph dial rings with logo safe zone.",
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
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "uRingCount",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uTickDensity",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 8.0,
      "MAX": 48.0
    },
    {
      "NAME": "uDirection",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0) * uDirection;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float rings = 0.0;
  for (int i = 1; i <= 8; i++) {
    if (float(i) <= uRingCount) {
      float targetR = uCenterGap + float(i) * 0.08;
      float d = abs(r - targetR);
      float seg = sin(theta * (float(i) * 4.0) + t * float(i));
      if (seg > 0.0) {
        rings += 0.005 / (d + 0.001) * uGlow;
      }
    }
  }
  
  float ticks = abs(sin(theta * uTickDensity));
  ticks = smoothstep(0.9, 0.95, ticks) * step(uCenterGap, r) * step(r, uCenterGap + 0.3);
  
  vec3 col = vec3(0.0, 0.9, 1.0) * rings + vec3(0.8, 0.9, 1.0) * ticks * (1.0 + audioHigh);
  col += vec3(0.2, 0.5, 1.0) * audioLow * 0.5;
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
