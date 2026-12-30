/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Razor-bright optical caustic webs drift across a crystalline macro floor, where three-octave trigonometric domain warping splits each converging crease into crisp prismatically dispersed R, G, and B filaments.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float causticOctave(vec2 p, float t) {
  vec2 q = p;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    q += vec2(sin(q.y * 1.4 + t * 0.8 + fi), cos(q.x * 1.3 - t * 0.7 + fi)) * 0.45;
  }
  return length(sin(q) * cos(q.yx));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aLow = shapeAudio(uAudioLow);
  
  vec2 p = uv * uScale;
  p += vec2(sin(p.y * 0.8 + t), cos(p.x * 0.8 + t)) * (uWarp * (0.5 + aLow * 0.5));
  
  float rVal = causticOctave(p - vec2(uDispersion), t);
  float gVal = causticOctave(p, t);
  float bVal = causticOctave(p + vec2(uDispersion), t);
  
  vec3 col;
  col.r = pow(1.0 / (abs(rVal) + 0.04), uGlow) * 0.06;
  col.g = pow(1.0 / (abs(gVal) + 0.04), uGlow) * 0.06;
  col.b = pow(1.0 / (abs(bVal) + 0.04), uGlow) * 0.06;
  
  col += vec3(0.01, 0.03, 0.08); // deep crystal underwater base
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
