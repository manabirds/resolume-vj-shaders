/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An infinitely repeating porous minimal surface curves smoothly through space, glowing with internal edge luminescence. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 }, { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  if (length(uv) < uCenterGap) { gl_FragColor = vec4(0.0); return; }
  float t = mod(TIME * uSpeed, 8.0);
  vec3 ro = vec3(0.0, 0.0, t);
  vec3 rd = normalize(vec3(uv, 1.0));
  float d = 0.0;
  float acc = 0.0;
  for (int i = 0; i < 48; i++) {
    vec3 p = ro + rd * d;
    vec3 q = p * uScale;
    float gy = abs(dot(sin(q), cos(q.zxy))) - uThickness;
    if (gy < 0.01) { acc += 1.0; }
    d += max(abs(gy), 0.02);
  }
  vec3 col = vec3(0.0, 0.9, 0.8) * (acc * 0.05 * uGlow);
  col = (1.0 - exp(-col * 1.3));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
