/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Concentric shockwave rings expand rapidly from a bright stellar core accompanied by symmetric rotating laser beams slicing through space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uRingFreq",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uBeamCount",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBeamTightness",
      "TYPE": "float",
      "DEFAULT": 40.0,
      "MIN": 10.0,
      "MAX": 120.0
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  // Shockwave rings
  float ringWave = sin(r * uRingFreq - t * 4.0);
  float ring = pow(max(ringWave, 0.0), 8.0) * exp(-r * 1.5);
  
  // Rotating beams
  float beamAngle = theta - t * 0.5;
  float beam = pow(abs(cos(beamAngle * uBeamCount)), uBeamTightness);
  
  // Star core
  float core = smoothstep(0.2, 0.0, r) * (1.0 + audioL * 2.0);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.8, 1.0) * ring * (1.0 + audioL * 3.0);
  col += vec3(0.7, 0.2, 1.0) * beam * exp(-r * 2.0);
  col += vec3(0.9, 0.95, 1.0) * core;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
