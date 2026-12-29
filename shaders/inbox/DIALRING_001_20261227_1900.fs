/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["DIALRING"],
  "DESCRIPTION": "Futuristic HUD chronograph dial rings rotate in opposite directions around a clean pitch-black center safe zone designed for DJ logos. [Layer3 / Blend: Add or Screen]",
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
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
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
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTickDensity",
      "TYPE": "float",
      "DEFAULT": 36.0,
      "MIN": 12.0,
      "MAX": 72.0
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  if (r > uCenterGap && r < 1.1) {
    float ringId = floor(r * uRingCount);
    float dir = mod(ringId, 2.0) == 0.0 ? 1.0 : -1.0;
    float rotTheta = theta + t * dir * uDirection + ringId;
    
    // Tick marks
    float tick = abs(sin(rotTheta * uTickDensity));
    float tickMask = smoothstep(0.75, 0.85, tick);
    
    // Ring lines
    float ringLine = abs(fract(r * uRingCount) - 0.5);
    float ringMask = smoothstep(0.05, 0.15, ringLine);
    
    float pattern = (tickMask * 0.7 + (1.0 - ringMask) * 0.5);
    pattern *= (1.0 + audioKick * 0.5);
    
    vec3 ringColor = mix(vec3(0.1, 0.7, 1.0), vec3(0.8, 0.9, 1.0), ringId / uRingCount);
    ringColor += vec3(0.9, 0.3, 0.6) * audioHigh;
    col = ringColor * pattern * uGlow;
  }

  // Center void safety
  float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap, r);
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
