/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A hypnotic Op-Art optical illusion renders spherical lens distortion arcs that warp background geometry into mesmerizing concentric ripples.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float beat = shapeAudio(audioBass);
  
  float r = length(uv);
  float bulgeAmount = uBulge + 0.15 * beat;
  float distortedR = r / (1.0 + bulgeAmount * (1.0 - r));
  
  float theta = atan(uv.y, uv.x);
  float pattern = sin(distortedR * uScale * 10.0 - t * 2.0 + theta * uArcFreq);
  
  float arcMask = abs(pattern) / max(fwidth(pattern), 1e-4);
  float line = smoothstep(0.8, 0.0, arcMask);
  
  vec3 col = vec3(0.1, 0.8, 0.9) * line * (1.0 + uGlow);
  col += vec3(0.8, 0.2, 0.9) * smoothstep(0.0, 1.0, r) * 0.3;
  
  float safeMask = smoothstep(uCenterDim, uCenterDim + 0.1, r);
  col *= safeMask;
  
  col = col / (1.0 + col);
  col = acesApprox(col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
