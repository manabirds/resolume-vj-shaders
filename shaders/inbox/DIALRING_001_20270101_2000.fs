/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic glowing chronograph dials rotate concentrically around a wide pitch-black center logo sanctuary.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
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
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uRingCount",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uTickDensity",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 16.0,
      "MAX": 96.0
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed * uDirection;
  vec3 col = vec3(0.0);
  
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  if (r > uCenterGap) {
    for (int i = 0; i < 8; i++) {
      float fi = float(i);
      if (fi >= uRingCount) continue;
      
      float ringRadius = uCenterGap + 0.06 * (fi + 1.0);
      float ringDist = abs(r - ringRadius);
      float ringMask = smoothstep(0.01, 0.002, ringDist);
      
      float dir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
      float ticks = step(0.8, cos(theta * uTickDensity + t * dir * 2.0));
      
      vec3 ringColor = mix(
        vec3(0.0, 0.7, 1.0),
        vec3(0.8, 0.9, 1.0),
        fi / uRingCount
      );
      
      col += ringColor * (ringMask * 0.5 + ticks * ringMask * (1.0 + bass)) * uGlow;
    }
  }
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
