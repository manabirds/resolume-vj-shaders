/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking epicyclic trochoid loops shimmer with thin-film chromatic dispersion while leaving the viewport core completely clear.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75},
    {"NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0},
    {"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0}
  ]
}*/
vec3 thinFilmSpectrum(float pathDiff) {
  return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  // Epitrochoid approximation via analytical distance field simulation
  float R = 0.35;
  float r_inner = 0.12;
  float d = 0.25;
  
  float minDist = 10.0;
  for(int i = 0; i < 8; i++) {
    float phi = t + float(i) * 0.785398;
    float x = (R + r_inner) * cos(phi) - d * cos((R + r_inner) * phi / r_inner);
    float y = (R + r_inner) * sin(phi) - d * sin((R + r_inner) * phi / r_inner);
    vec2 pt = vec2(x, y);
    minDist = min(minDist, length(uv - pt));
  }
  
  float lineMask = smoothstep(0.02 + 0.005 * uAudioGain, 0.002, abs(minDist - 0.1));
  
  // Thin film interference color
  vec3 col = thinFilmSpectrum(minDist * 10.0 + t) * lineMask * uGlow;
  
  // Safe zone mask
  float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
  col *= safeMask;
  
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha *= smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col, alpha);
}
