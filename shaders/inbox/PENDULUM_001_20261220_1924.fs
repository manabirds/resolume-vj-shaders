/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic Pendulum Orbs Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  vec3 col = vec3(0.0);
  float midPulse = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 1.5;
  
  for (int i = 0; i < 20; i++) {
    if (float(i) >= uOrbCount) break;
    float fi = float(i);
    float xPivot = (fi / (uOrbCount - 1.0) - 0.5) * 1.4;
    vec2 pivot = vec2(xPivot, 0.52);
    
    float lengthArm = 0.55 + fi * 0.022;
    float freq = 1.0 + fi * uDetune;
    float theta = sin(t * freq) * 0.45;
    vec2 orbPos = pivot + vec2(sin(theta), -cos(theta)) * lengthArm;
    
    float dLine = segDist(uv, pivot, orbPos);
    float lineGlow = exp(-dLine * 140.0) * 0.35;
    
    float dOrb = length(uv - orbPos);
    float orbCore = exp(-dOrb * (1.0 / (uOrbSize + 0.001)) * 4.0);
    float orbHalo = exp(-dOrb * 25.0) * 0.45;
    
    vec3 orbCol = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.28318 + fi * 0.28 + hueShift * 6.28318);
    vec3 renderOrb = mix(orbCol, vec3(1.0), orbCore);
    
    col += (lineGlow * vec3(0.4, 0.6, 0.9) + renderOrb * (orbCore * 1.8 + orbHalo)) * (1.0 + midPulse);
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
