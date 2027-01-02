/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Radial glowing optical fiber strands emanate outward from a clean pitch-black center circular logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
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
  float a = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float fibers = floor(uFiberCount);
  float id = floor((a + 3.14159265) / 6.2831853 * fibers);
  float fAng = (id + 0.5) / fibers * 6.2831853 - 3.14159265;
  
  float localA = a - fAng;
  localA += uTipCurl * sin(r * uScale - t);
  
  float d = abs(localA) * r;
  float lineMask = smoothstep(0.015, 0.0, d) * smoothstep(uCenterGap, uCenterGap + 0.05, r);
  
  float bass = shapeAudio(uAudioLow);
  float pulse = fract(r * 3.0 - t * uPulseRate + bass * 0.5);
  float spark = smoothstep(0.8, 1.0, pulse) * smoothstep(uCenterGap, 1.0, r);
  
  vec3 col = vec3(0.1, 0.7, 1.0) * lineMask * uGlow;
  col += vec3(0.8, 1.0, 0.9) * spark * (1.0 + uAudioHigh * 2.0);
  
  if (r < uCenterGap) col = vec3(0.0);
  col = col / (1.0 + col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
