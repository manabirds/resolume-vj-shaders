/*{
  "DESCRIPTION": "[Layer4 / Main Loop] Y2K iridescent liquid chrome mercury ripples with analytical 2.5D reflections and thin-film rainbow sheen.",
  "CREDIT": "VJ Local Generator (LIQUIDCHROME)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "LIQUIDCHROME", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hField(vec2 p, float t) {
  float v = 0.0;
  for (int i = 0; i < 4; i++) {
    float fi = float(i) + 1.0;
    p += vec2(sin(p.y * fi + t * 0.8), cos(p.x * fi - t * 0.7)) * (0.45 / fi);
    v += sin(p.x + p.y) * (0.5 / fi);
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec2 p = uv * uScale;
  float e = 0.012;
  float h0 = hField(p, t);
  float hx = hField(p + vec2(e, 0.0), t);
  float hy = hField(p + vec2(0.0, e), t);
  vec3 N = normalize(vec3((h0 - hx) * 18.0, (h0 - hy) * 18.0, 1.0));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);
  float fres = pow(1.0 - max(N.z, 0.0), 2.4);
  vec3 irid = 0.55 + 0.45 * cos(6.28318 * (fres * 1.8 * uIridescence + R.y * 0.8 + t * 0.2 + vec3(0.0, 0.33, 0.67)));
  float spec = pow(max(dot(N, normalize(vec3(cos(t), sin(t * 0.7), 0.9))), 0.0), 48.0);
  vec3 chrome = mix(vec3(0.06, 0.08, 0.14), vec3(0.92, 0.96, 1.0), smoothstep(-0.4, 0.5, R.y));
  vec3 col = mix(chrome, irid, 0.45 + 0.45 * fres) + vec3(1.0) * spec * (1.2 + mid * 1.4);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
