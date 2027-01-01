/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sleek futuristic Art Deco architectural lines form stepped symmetric arches framing a large pitch-black center.",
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
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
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
      "NAME": "uStepCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "uRayCount",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 8.0,
      "MAX": 32.0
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec2 suv = vec2(abs(uv.x), uv.y);
  
  float r = length(uv);
  
  if (r > uCenterGap) {
    for (int i = 0; i < 12; i++) {
      float fi = float(i);
      if (fi >= uStepCount) continue;
      
      float archRadius = uCenterGap + 0.05 * (fi + 1.0);
      float archDist = abs(r - archRadius);
      float archMask = smoothstep(0.008, 0.002, archDist);
      
      float sweep = sin(t + fi * 0.5 + bass * 2.0) * 0.5 + 0.5;
      
      vec3 decoColor = mix(
        vec3(0.9, 0.95, 1.0),
        vec3(0.0, 0.8, 1.0),
        fi / uStepCount
      );
      
      col += decoColor * archMask * (0.8 + sweep * 0.8) * uGlow;
    }
  }
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
