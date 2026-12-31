/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped golden ziggurat architectural frames contract rhythmically toward an expansive obsidian center logo safe zone.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7},
    {"NAME": "uStepCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0},
    {"NAME": "uRayCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(uAudioLow);
  
  // Center safe zone mask
  float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
  
  // Stepped arches using absolute cartesian symmetry
  vec2 st = abs(uv);
  float stepSize = 0.04;
  float ziggurat = 0.0;
  for(int i = 0; i < 16; i++) {
    if(float(i) >= uStepCount) break;
    float edgeDist = abs(st.x + st.y - (0.2 + float(i) * stepSize + 0.02 * sin(t + bass)));
    ziggurat += smoothstep(0.008, 0.001, edgeDist);
  }
  
  // Sunburst rays
  float rays = sin(a * uRayCount + t) * 0.5 + 0.5;
  rays *= smoothstep(uCenterGap, uCenterGap + 0.3, r) * (1.0 - smoothstep(0.8, 0.9, r));
  
  vec3 col = vec3(0.9, 0.8, 0.5) * ziggurat * uGlow;
  col += vec3(0.1, 0.7, 0.9) * rays * (0.5 + 0.5 * uAudioMid);
  
  // Edge sweeps along pillars
  float sweep = exp(-abs(st.x - 0.25) * 40.0) * smoothstep(0.0, 1.0, sin(uv.y * 5.0 - t * 3.0));
  col += vec3(1.0) * sweep * (0.5 + bass);
  
  col *= safeMask;
  col = acesApprox(col);
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col, alpha);
}
