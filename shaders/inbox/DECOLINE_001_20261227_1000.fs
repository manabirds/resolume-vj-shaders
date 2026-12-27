/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gleaming fluted pilasters and radial sunburst corner fans carve an opulent proscenium border, channeling crisp ascending light pulses cleanly around an expansive pitch-black central logo void.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uStepCount",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uRayCount",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  vec2 st = abs(uv);
  float kick = shapeAudio(uAudioLow);
  
  float archMask = step(uCenterGap, max(st.x, st.y));
  
  float steps = 0.0;
  for(float i = 1.0; i <= 6.0; i++) {
    if(i > uStepCount) continue;
    float border = 0.5 - i * 0.04;
    float d = abs(max(st.x, st.y) - border);
    steps += smoothstep(0.008, 0.0, d);
  }
  
  float cornerDist = length(st - vec2(0.45, 0.45));
  float sunburst = pow(abs(sin(atan(st.y - 0.45, st.x - 0.45) * uRayCount + t)), 20.0) * smoothstep(0.3, 0.0, cornerDist);
  
  float pulseWave = sin(uv.y * 10.0 - t * 4.0) * 0.5 + 0.5;
  float lightChase = steps * (0.5 + 0.5 * pulseWave) * (1.0 + kick * 2.0);
  
  vec3 gold = vec3(1.0, 0.85, 0.5);
  vec3 platinum = vec3(0.9, 0.95, 1.0);
  
  vec3 col = platinum * lightChase * uGlow + gold * sunburst * 1.5;
  col *= archMask;
  col = acesApprox(col);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
