/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] LED Dot-Matrix Wavefield Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(tLoop), sin(tLoop));
  float lowKick = shapeAudio(uAudioLow);
  
  vec2 gCoord = uv * uGridScale;
  vec2 cellId = floor(gCoord);
  vec2 cellUv = fract(gCoord) - 0.5;
  vec2 centerPos = (cellId + 0.5) / uGridScale;
  
  float d1 = length(centerPos - tCirc * 0.25);
  float d2 = length(centerPos + tCirc * 0.25);
  float wave = sin(d1 * uWaveFreq * 6.28318 - tLoop * 3.0) + cos(d2 * uWaveFreq * 5.0 + tLoop * 2.0);
  float amp = clamp(0.5 + 0.25 * wave + lowKick * 0.4, 0.0, 1.0);
  
  float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float dotDist = length(cellUv);
  float aa = fwidth(dotDist);
  float dotShape = smoothstep(radius, radius - max(aa, 0.015), dotDist);
  float dotGlow = 0.008 / (max(dotDist - radius, 0.0) + 0.02) * amp;
  
  vec3 baseColor = mix(vec3(0.05, 0.8, 0.95), vec3(1.0, 0.2, 0.85), smoothstep(0.5, 0.95, amp));
  baseColor += vec3(0.8) * pow(amp, 4.0) * (1.0 + lowKick * 2.0);
  
  vec3 col = baseColor * (dotShape + dotGlow);
  col = col / (col + vec3(1.0));
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
