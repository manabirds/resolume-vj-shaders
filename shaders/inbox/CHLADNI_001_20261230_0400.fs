/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Complex geometric standing-wave resonance filaments form intricate symmetric nodal patterns that dissolve and reform with audio frequencies.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uModeN",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uModeM",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.005,
      "MAX": 0.1
    },
    {
      "NAME": "uAudioSub",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ] 
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioMod = shapeAudio(uAudioSub) * 2.0;
  
  uv *= uScale;
  float x = uv.x + 0.5;
  float y = uv.y + 0.5;
  
  float n = uModeN + sin(t) * audioMod;
  float m = uModeM + cos(t) * audioMod;
  
  float a = 1.0;
  float b = 1.0;
  float f = a * sin(n * 3.14159265 * x) * sin(m * 3.14159265 * y) + b * sin(m * 3.14159265 * x) * sin(n * 3.14159265 * y);
  
  float gradX = a * n * 3.14159265 * cos(n * 3.14159265 * x) * sin(m * 3.14159265 * y) + b * m * 3.14159265 * cos(m * 3.14159265 * x) * sin(n * 3.14159265 * y);
  float gradY = a * m * 3.14159265 * sin(n * 3.14159265 * x) * cos(m * 3.14159265 * y) + b * n * 3.14159265 * sin(m * 3.14159265 * x) * cos(n * 3.14159265 * y);
  float gradMag = max(length(vec2(gradX, gradY)), 0.0001);
  
  float lineDist = abs(f) / gradMag;
  float filament = smoothstep(uLineWidth, 0.0, lineDist);
  
  vec3 col = vec3(0.0, 0.75, 1.0) * filament * (1.0 + audioMod);
  col += vec3(0.8, 0.1, 0.9) * smoothstep(uLineWidth * 2.0, 0.0, lineDist) * 0.5;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
