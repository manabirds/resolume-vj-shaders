/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0,0.0)), hash21(i + vec2(1.0,0.0)), u.x),
             mix(hash21(i + vec2(0.0,1.0)), hash21(i + vec2(1.0,1.0)), u.x), u.y);
}

float fbm(vec2 p, vec2 tC) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p + tC);
    p = p * 2.04 + vec2(1.7, 3.2);
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y /= max(1.0 - uv.y * uTilt, 0.2);
  
  float t = mod(TIME * speed * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.7;
  
  float h = fbm(uv * uScale, tCirc);
  float levels = uLevels;
  float lineDist = abs(fract(h * levels) - 0.5) / max(fwidth(h * levels), 0.0001);
  float line = 1.0 - smoothstep(0.0, 1.2, lineDist);
  
  float audio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  vec3 cyan = vec3(0.05, 0.9, 1.0);
  vec3 gold = vec3(1.0, 0.75, 0.15);
  vec3 lineCol = mix(cyan, gold, smoothstep(0.4, 0.7, h + hueShift));
  
  vec3 col = lineCol * line * (1.1 + audio * 1.5 * smoothstep(0.6, 0.8, h));
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
