/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Op-Art spherical bulge distortion with ice-white and cyan geometric arcs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = shapeAudio(uAudioLow);
  
  float bulgeAmt = uBulge + kick * 0.25;
  float rDistorted = r * (1.0 + bulgeAmt * r * r);
  
  float freq = uArcFreq + sin(t) * 2.0;
  float wave = sin(rDistorted * freq - t * 2.0 + th * 3.0);
  float d = abs(wave) / max(fwidth(wave), 1e-4);
  float intensity = smoothstep(0.8, 0.0, d) * uGlow;
  
  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 white = vec3(0.95, 0.98, 1.0);
  vec3 violet = vec3(0.5, 0.1, 0.9);
  
  col += mix(cyan, white, sin(th * 2.0 + t) * 0.5 + 0.5) * intensity;
  col += violet * smoothstep(0.5, 0.0, r) * 0.3;
  
  float centerMask = smoothstep(0.0, 0.3 + uCenterDim * 0.5, r);
  col *= centerMask;
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
