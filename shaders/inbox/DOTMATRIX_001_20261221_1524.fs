/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] LED dot-matrix wave field with amplitude interference.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow + audioBass * 0.9, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 localUV = fract(gridUV) - 0.5;
  
  vec2 center = cellId / uGridScale;
  float dist = length(center);
  
  float wave1 = sin(dist * uWaveFreq * 6.28318 - tLoop * 2.0);
  float wave2 = cos(center.x * 4.0 + center.y * 3.0 + tLoop);
  float amp = (wave1 + wave2) * 0.25 + 0.5;
  amp = clamp(amp + kick * 0.35, 0.0, 1.0);
  
  float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(localUV) - radius;
  float dotShape = smoothstep(0.04, 0.0, d);
  
  vec3 colNormal = mix(vec3(0.0, 0.7, 1.0), vec3(0.8, 0.9, 1.0), amp);
  vec3 colPeak = vec3(1.0, 0.1, 0.7);
  vec3 dotCol = mix(colNormal, colPeak, smoothstep(0.65, 0.95, amp) + hueShift);
  
  vec3 col = dotCol * dotShape * (1.0 + kick * 1.5);
  col = col / (col + vec3(1.0));
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
