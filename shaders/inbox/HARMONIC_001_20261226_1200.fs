/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings pulse horizontally across the screen, reacting with precise nodal amplitude modulations while preserving wide negative space for layer overlays.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uStrings",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "uHarmonics",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uAmplitude",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.01,
      "MAX": 0.16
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
#define PI 3.14159265359

float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float aLow = shapeAudio(uAudioLow);
  float aMid = shapeAudio(uAudioMid);
  float aHigh = shapeAudio(uAudioHigh);
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 16; i++) {
    float fi = float(i);
    if (fi >= uStrings) break;
    
    float yNorm = (fi / max(uStrings - 1.0, 1.0) - 0.5) * 0.8;
    float bandEnergy = (i < 5) ? aLow : ((i < 11) ? aMid : aHigh);
    
    float mode = floor(mod(float(i), uHarmonics)) + 1.0;
    float omega = t * (1.0 + float(i) * 0.15);
    
    float disp = sin(PI * mode * (uv.x + 0.5)) * sin(omega) * uAmplitude * (1.0 + bandEnergy * 2.5);
    float dist = abs(uv.y - (yNorm + disp));
    
    float intensity = 0.0015 / (dist * dist + 0.002);
    intensity *= smoothstep(0.5, 0.0, abs(uv.x));
    
    vec3 stringColor = mix(
      vec3(0.0, 0.9, 1.0), 
      mix(vec3(0.5, 0.1, 0.9), vec3(1.0), step(10.0, fi)), 
      fi / 16.0
    );
    
    col += stringColor * intensity * (0.6 + bandEnergy * 1.4);
  }
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
