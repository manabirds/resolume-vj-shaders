/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A wall of vertical architectural LED light tubes glide vertically in alternating opposition while framing a pristine dark center logo zone.",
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
      "NAME": "uTubeCount",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uSegLen",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.2,
      "MAX": 0.8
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = shapeAudio(uAudioLow);
  
  // Center logo safety void
  float centerVoid = smoothstep(uCenterGap * 0.5, uCenterGap, abs(uv.y));
  
  float tubeId = floor((uv.x + 0.5) * uTubeCount);
  float tubeUvX = fract((uv.x + 0.5) * uTubeCount) - 0.5;
  
  float dir = mod(tubeId, 2.0) == 0.0 ? uDirection : -uDirection;
  float glide = uv.y + t * dir * (0.5 + 0.1 * tubeId);
  
  float seg = cos(glide * uSegLen * 6.2831853);
  float tubeSdf = abs(tubeUvX) - 0.08;
  float tubeMask = smoothstep(0.03, 0.0, tubeSdf);
  
  float glow = smoothstep(0.2, 0.9, seg) * tubeMask * centerVoid;
  glow *= (1.0 + audioBoost * 2.0);
  
  vec3 col = mix(
    vec3(0.0, 0.4, 0.9), 
    vec3(0.9, 0.95, 1.0), 
    seg * 0.5 + 0.5
  ) * glow * uGlow;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
