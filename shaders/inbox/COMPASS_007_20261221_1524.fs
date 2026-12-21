/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial astrolabe compass and orbital tilted rings.",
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
  uv /= uScale;
  float midHit = pow(clamp(uAudioMid + audioMed * 0.8, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float ring1 = abs(r - 0.42);
  float ring2 = abs(r - 0.38);
  col += vec3(0.0, 0.85, 1.0) * (exp(-ring1 * 40.0) + exp(-ring2 * 45.0));
  
  float ticks = abs(sin(a * uTicks * 0.5));
  float tickMask = smoothstep(0.42, 0.40, r) * smoothstep(0.38, 0.40, r);
  col += vec3(1.0, 0.9, 0.5) * exp(-ticks * 16.0) * tickMask * 2.0;
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = tLoop * (fi * 0.4 + 0.6) * ((mod(fi, 2.0) == 0.0) ? 1.0 : -1.0);
    mat2 m = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 pRot = m * uv;
    pRot.y /= max(1.0 - uTilt * 0.65, 0.05);
    float dEll = abs(length(pRot) - (0.28 + fi * 0.04));
    col += vec3(0.9, 0.75, 0.2) * exp(-dEll * 35.0) * (0.8 + midHit * 1.2);
  }
  
  float star = abs(sin(a * 4.0));
  float starD = smoothstep(0.32, 0.0, r) * exp(-star * 10.0);
  col += vec3(1.0, 1.0, 1.0) * starD * 1.5;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
