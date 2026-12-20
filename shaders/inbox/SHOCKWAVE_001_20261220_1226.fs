/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric Energy Shockwaves with Dispersion",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float noise(vec2 p) {
  return sin(p.x * 12.9898 + p.y * 78.233) * 43758.5453;
}

float waveSDF(vec2 uv, float radius, float jagged) {
  float angle = atan(uv.y, uv.x);
  float spike = abs(sin(angle * 8.0 + sin(angle * 4.0))) * jagged;
  return abs(length(uv) - (radius + spike));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float audioPeak = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 4; i++) {
    if (float(i) < uWaves) {
      float progress = fract(t * 0.4 + float(i) * 0.25);
      float radius = progress * 1.2 * (1.0 + audioPeak * 0.3);
      float fade = smoothstep(1.0, 0.0, progress);
      
      float dR = waveSDF(uv, radius + uDispersion, uJaggedness);
      float dG = waveSDF(uv, radius, uJaggedness);
      float dB = waveSDF(uv, radius - uDispersion, uJaggedness);
      
      float rGlow = (0.008 / max(dR, 0.001)) * fade;
      float gGlow = (0.008 / max(dG, 0.001)) * fade;
      float bGlow = (0.008 / max(dB, 0.001)) * fade;
      
      col.r += rGlow * 1.0;
      col.g += gGlow * 0.3 + bGlow * 0.5;
      col.b += bGlow * 1.0 + rGlow * 0.4;
    }
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
