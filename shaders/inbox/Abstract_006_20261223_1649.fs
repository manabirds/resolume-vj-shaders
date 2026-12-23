/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vibrant neon plasma vortex and fluid aurora background visual.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
  vec2 p = uv * uScale;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(sin(p.y * fi + t), cos(p.x * fi - t)) / fi * uWarp;
  }
  float plasma = sin(p.x + p.y + t) + cos(p.x - p.y - t);
  vec3 col = vec3(0.5 + 0.5 * sin(plasma + vec3(0.0, 2.0, 4.0)));
  col += vec3(0.0, 0.6, 1.0) * (0.5 + audioBoost);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
