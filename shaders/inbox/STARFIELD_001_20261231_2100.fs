/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails streak outward from a protected center safe zone simulating hyperspace forward flight.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float hash12(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed;
  float bass = shapeAudio(audioBass + uAudioLow);
  
  vec3 col = vec3(0.0);
  
  if (r > uSpread) {
    // Polar cell hashing across 3 depth layers
    for (int i = 1; i <= 3; i++) {
      float fi = float(i);
      float cellId = floor(a * 8.0 * uDensity * fi + fi * 3.7);
      float rnd = hash12(vec2(cellId, fi));
      
      float speedFactor = (0.5 + rnd * 1.5) * (1.0 + bass * 2.0);
      float distPos = fract(t * speedFactor * 0.2 + rnd);
      float targetR = distPos * 1.2;
      
      float streak = smoothstep(uTrailLength, 0.0, abs(r - targetR)) * smoothstep(0.3, 0.0, abs(a - (cellId / (8.0 * uDensity * fi))));
      vec3 streakCol = mix(vec3(0.0, 0.85, 1.0), vec3(0.9, 0.9, 1.0), rnd);
      col += streakCol * streak * (1.0 / fi) * (1.0 + bass * 1.5);
    }
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
