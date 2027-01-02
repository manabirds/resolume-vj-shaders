/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Thousands of razor-sharp anti-aliased LED dots swell and shimmer across a pitch-black matrix as colliding radial and planar waves sweep through the field.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  // Discrete cellular grid subdivision
  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellFract = fract(gridUV) - 0.5;
  
  vec2 cellCenter = (cellId + 0.5) / uGridScale;
  float rCenter = length(cellCenter);
  
  // Dual wave interference: radial ripple + diagonal plane sweep
  float wave1 = sin(rCenter * uWaveFreq * 6.28318 - t * 2.0);
  float wave2 = cos((cellCenter.x + cellCenter.y) * uWaveFreq * 3.14159 + t);
  float amp = (wave1 + wave2) * 0.25 + 0.5;
  amp = clamp(amp * (1.0 + lowKick * 0.65), 0.0, 1.0);
  
  // Modulate circular dot radius
  float dotRadius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(cellFract);
  float fw = max(fwidth(d), 0.015);
  float dotShape = smoothstep(dotRadius + fw, dotRadius - fw, d);
  
  // Color palette: normal cyan to ice-blue, peak flash magenta to white
  vec3 colBase = mix(vec3(0.0, 0.85, 1.0), vec3(0.2, 0.5, 1.0), sin(rCenter * 4.0 + t) * 0.5 + 0.5);
  vec3 colPeak = vec3(1.0, 0.2, 0.8);
  vec3 col = mix(colBase, colPeak, smoothstep(0.7, 1.0, amp));
  col = mix(col, vec3(1.0, 1.0, 1.0), smoothstep(0.85, 1.0, amp) * (0.5 + lowKick * 0.5));
  col *= dotShape * (amp * 1.5);
  
  // Anti-whiteout tonemapping & black-floor alpha
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
