/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Celestial Astrolabe Compass [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float midKick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);

  float r1 = abs(r - 0.44);
  float r2 = abs(r - 0.46);
  float r3 = abs(r - 0.22);
  float rings = smoothstep(0.003, 0.0, r1) + smoothstep(0.003, 0.0, r2) + smoothstep(0.002, 0.0, r3);
  col += vec3(0.9, 0.75, 0.3) * rings * (1.0 + midKick * 1.5);

  float tickA = fract(ang * uTicks / 6.2831853);
  float tickM = smoothstep(0.08, 0.0, abs(tickA - 0.5)) * step(0.43, r) * step(r, 0.47);
  col += vec3(0.8, 0.9, 1.0) * tickM * 1.8;

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
    vec2 tuv = uv * rot(t * dir * (0.3 + fi * 0.15) + fi * 0.785);
    tuv.y /= max(1.0 - uTilt * (0.4 + fi * 0.15), 0.1);
    float er = abs(length(tuv) - (0.32 + fi * 0.035));
    float eLine = smoothstep(0.004, 0.0, er);
    float eGlow = exp(-er * 60.0) * 0.35;
    vec3 cOrbit = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.8, 0.4), fi * 0.3);
    col += cOrbit * (eLine + eGlow) * (1.0 + midKick * 1.8);
  }

  vec2 suv = uv * rot(t * 0.5);
  float star = min(abs(suv.x), abs(suv.y));
  float starM = smoothstep(0.003, 0.0, star) * step(r, 0.18);
  col += vec3(1.0) * starM * 2.0;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
