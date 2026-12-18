/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Topographic Elevation Contour Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float noise(vec2 p) {
  return sin(p.x) * sin(p.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for(int i=0; i<4; i++) {
    v += a * noise(p);
    p *= 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * tau;
  
  vec2 p = uv;
  p.y /= max(1.0 - uv.y * uTilt, 0.2);
  p *= uScale;
  p += vec2(cos(t), sin(t));
  
  float h = fbm(p);
  float val = h * uLevels;
  float line = abs(fract(val - 0.5) - 0.5) / max(fwidth(val), 0.0001);
  float contour = smoothstep(1.5, 0.0, line);
  
  vec3 lowCol = vec3(0.0, 0.8, 1.0);
  vec3 highCol = vec3(1.0, 0.8, 0.2);
  vec3 col = mix(lowCol, highCol, smoothstep(-0.3, 0.3, h)) * contour;
  col += highCol * contour * pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 0.8;
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
