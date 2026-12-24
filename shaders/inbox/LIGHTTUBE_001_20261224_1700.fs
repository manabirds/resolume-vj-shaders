/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vertical LED light tubes with symmetrical glide",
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
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uTubeCount",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 32.0
    },
    {
      "NAME": "uSegLen",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  float phaseT = loopT * 6.2831853;
  
  // Center horizontal gap protection
  if (abs(uv.x) < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float cellId = floor(uv.x * uTubeCount + 0.5);
  float tubeX = fract(uv.x * uTubeCount + 0.5) - 0.5;
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float glide = uv.y + (phaseT * uDirection + cellId * 1.5);
  float wave = abs(sin(glide * (3.14159 / uSegLen)));
  float tubeMask = smoothstep(0.05, 0.0, abs(tubeX));
  
  float luma = pow(wave, 2.0) * tubeMask * (0.8 + 1.2 * audioBoost) * uGlow;
  vec3 col = vec3(0.7, 0.9, 1.0) * luma;
  
  col = col / (1.0 + col);
  col = mix(col, vec3(0.0), smoothstep(0.02, 0.08, luma) == 0.0 ? 1.0 : 0.0);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
