/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Mainstage EDM festival neon perspective tunnel.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": false } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0;
  vec2 p = uv * uScale;
  float r = length(p);
  float a = atan(p.y, p.x);
  float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  for (int i = 0; i < 6; i++) {
    float z = mod(float(i) * 0.5 - t * 2.0, 3.0);
    float size = 0.3 / (z + 0.1);
    float d = abs(max(abs(p.x), abs(p.y)) - size);
    float intensity = 0.002 / (d * d + 0.001) / (z + 0.2);
    vec3 gateCol = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.0, 0.6), float(i) / 5.0);
    col += gateCol * intensity * (1.0 + bass * 1.5);
  }
  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
