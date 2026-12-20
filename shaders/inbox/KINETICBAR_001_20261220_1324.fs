/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic Stage Lighting Rig",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 acesFilm(vec3 x) {
  float a = 2.51, b = 0.03, c = 2.43, d = 0.59, e = 0.14;
  return clamp((x*(a*x+b))/(x*(c*x+d)+e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float flash = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5) * 2.0;

  vec3 col = vec3(0.0);
  for (int i = 0; i < 12; i++) {
    if (float(i) >= uBarCount) break;
    float fi = float(i);
    float phaseShift = fi * 0.5235987;
    float xPos = (fi + 0.5) * (uSpread / uBarCount);
    float yOff = sin(t + phaseShift) * 0.25;
    float tilt = cos(t * 0.5 + phaseShift) * 0.15;
    vec2 a = vec2(xPos - tilt, -0.25 + yOff);
    vec2 b = vec2(xPos + tilt, 0.25 + yOff);
    float d = segDist(p, a, b);
    float duty = 0.5 + 0.5 * sin(t * 2.0 + fi * 0.8);
    float strobeMult = mix(1.0, step(0.5, duty), uStrobe);
    float glow = (0.004 * (1.0 + flash)) / (d * d * 80.0 + 0.002) * strobeMult;
    vec3 barCol = mix(vec3(0.1, 0.8, 1.0), vec3(1.0, 0.7, 0.2), fi / 12.0);
    col += barCol * glow;
    col += vec3(1.0) * smoothstep(0.015, 0.002, d) * strobeMult * (1.2 + flash);
  }

  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
