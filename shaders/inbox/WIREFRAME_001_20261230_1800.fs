/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A retro-futuristic wireframe landscape scrolls endlessly toward a glowing horizon against a pitch-black night.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGridDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.4,
      "MAX": 3.0
    },
    {
      "NAME": "uMountainHeight",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHorizonGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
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
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.0, 0.8, 1.0);
  vec3 iceBlue = vec3(0.6, 0.9, 1.0);
  
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float horizonY = -0.1;
  
  if (uv.y < horizonY) {
    float perspective = 1.0 / max(horizonY - uv.y, 0.001);
    vec2 p = vec2(uv.x * perspective, perspective * 0.5 - t);
    p.x *= uGridDensity;
    
    float mountainMask = abs(uv.x) * uMountainHeight * (sin(p.y * 0.5) * 0.5 + 0.5);
    
    vec2 grid = abs(fract(p) - 0.5) / fwidth(p);
    float line = min(grid.x, grid.y);
    float wire = 1.0 - min(line, 1.0);
    
    col += cyan * wire * (perspective * 0.1) * (1.0 + audioKick);
    col += iceBlue * smoothstep(1.5, 0.0, horizonY - uv.y) * uHorizonGlow * 0.3;
  } else {
    float horizonGlowFactor = 1.0 / max(uv.y - horizonY, 0.001);
    col += iceBlue * exp(-horizonGlowFactor * 0.1) * uHorizonGlow * 0.5;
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
