/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An anti-aliased lattice of luminescent pixels pulses in rhythmic synchronization, creating undulating interference crests around a clean dark center.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.78539816;
  
  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellF = fract(gridUV) - 0.5;
  
  float distFromCenter = length(cellId / uGridScale);
  float bass = shapeAudio(uAudioLow);
  
  float wave = sin(distFromCenter * uWaveFreq * 6.28 - t) * cos(cellId.x * 0.2 + cellId.y * 0.2 + t);
  float amp = 0.5 + 0.5 * wave + bass * 0.6;
  
  float dotRadius = clamp(pow(amp, uDotContrast) * 0.42, 0.0, 0.46);
  float d = length(cellF);
  float dotSdf = smoothstep(dotRadius, dotRadius - 0.08, d);
  
  vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.1, 0.8), clamp(amp - 0.5, 0.0, 1.0));
  col += vec3(1.0, 1.0, 1.0) * pow(amp, 4.0) * 0.8;
  col *= dotSdf;
  
  float safeZone = smoothstep(0.2, 0.45, distFromCenter);
  col *= safeZone;
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
