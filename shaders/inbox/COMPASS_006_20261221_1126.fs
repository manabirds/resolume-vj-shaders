/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Celestial astrolabe compass overlay [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  float midFlash = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec3 col = vec3(0.0);
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  
  float ring1 = abs(r - 0.45) / max(fwidth(r), 1e-4);
  float ring2 = abs(r - 0.42) / max(fwidth(r), 1e-4);
  col += vec3(0.9, 0.75, 0.3) * (smoothstep(1.5, 0.0, ring1) + smoothstep(1.5, 0.0, ring2) * 0.7);
  
  float tickAngle = fract(ang * uTicks / 6.2831853);
  float tick = smoothstep(0.1, 0.0, abs(tickAngle - 0.5)) * step(0.42, r) * step(r, 0.45);
  col += vec3(1.0, 0.9, 0.6) * tick;
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float rot = t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * (0.6 + fi * 0.2);
    mat2 R = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 tuv = R * uv;
    tuv.y /= max(1.0 - uTilt * 0.6, 0.2);
    float elR = length(tuv);
    float elDist = abs(elR - (0.2 + fi * 0.07)) / max(fwidth(elR), 1e-4);
    vec3 orbitCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.3), fi * 0.33);
    col += orbitCol * smoothstep(1.6, 0.0, elDist) * (0.8 + midFlash * 1.5);
  }
  
  float star8 = pow(max(0.0, cos(ang * 8.0)), 12.0) * exp(-r * 8.0);
  float star4 = pow(max(0.0, cos(ang * 4.0 - t)), 16.0) * exp(-r * 4.0);
  col += vec3(1.0) * (star8 * 2.0 + star4 * 3.0) * (1.0 + midFlash * 2.0);
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
