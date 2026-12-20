/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic Pendulum Orbs Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioPulse = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 20; i++) {
    if (float(i) < uOrbCount) {
      float fi = float(i);
      float pivotX = (fi / (uOrbCount - 1.0) - 0.5) * 1.2;
      vec2 pivot = vec2(pivotX, 0.45);
      
      float freq = 1.0 + fi * uDetune;
      float angle = sin(t * freq) * 0.6;
      float len = 0.75;
      vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * len;
      
      // Thin Suspension Thread
      float threadD = segDist(uv, pivot, orbPos);
      float threadGlow = 0.0008 / max(threadD, 0.0005);
      
      // Glowing Orb Core
      float orbD = length(uv - orbPos);
      float orbGlow = (uOrbSize * (1.0 + audioPulse * 0.5)) / max(orbD, 0.0005);
      orbGlow = pow(orbGlow, 1.3);
      
      vec3 orbColor = mix(vec3(0.0, 1.0, 0.9), vec3(0.7, 0.1, 1.0), fi / uOrbCount);
      col += vec3(0.5) * threadGlow + orbColor * orbGlow;
    }
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
