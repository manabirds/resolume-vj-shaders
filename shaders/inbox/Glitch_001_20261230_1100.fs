/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast cybernetic data bands tear sideways across crisp pitch-black gaps as rapid scanline shear bursts split razor-sharp telemetry bars into offset red, green, and blue ghosts.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uBandDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 40.0 },
    { "NAME": "uSplitAmount", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash11(float p) { return fract(sin(p * 127.1) * 43758.5453123); }

float barPattern(vec2 p) {
  float line = step(0.45, fract(p.y * 3.0));
  float tick = step(0.3, fract(p.x * 6.0 + p.y * 2.0));
  return line * tick;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aHigh = shapeAudio(uAudioHigh);
  
  float row = floor(uv.y * uBandDensity);
  float burst = step(0.7 - aHigh * 0.35, fract(sin(row * 43.12 + t * 5.0) * 453.2));
  float shear = (hash11(row + floor(t * 12.0)) - 0.5) * 0.35 * uIntensity * burst;
  
  float split = uSplitAmount * (1.0 + aHigh * 2.0);
  vec2 uvR = vec2(uv.x + shear + split, uv.y);
  vec2 uvG = vec2(uv.x + shear, uv.y);
  vec2 uvB = vec2(uv.x + shear - split, uv.y);
  
  float r = barPattern(uvR * 4.0) * burst;
  float g = barPattern(uvG * 4.0) * burst;
  float b = barPattern(uvB * 4.0) * burst;
  
  vec3 col = vec3(r, g * 0.9, b * 1.2);
  col += vec3(0.0, 0.8, 1.0) * step(0.96, fract(uvG.y * uBandDensity)) * burst * 0.6;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
