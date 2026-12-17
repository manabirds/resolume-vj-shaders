/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0,0.0)), hash(i + vec2(1.0,0.0)), f.x),
             mix(hash(i + vec2(0.0,1.0)), hash(i + vec2(1.0,1.0)), f.x), f.y);
}

float fbm(vec2 p, vec2 c) {
  float v = 0.0, a = 0.5;
  for(int i = 0; i < 4; i++) {
    v += a * noise(p + c);
    p *= 2.05;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y /= (1.0 - uv.y * uTilt);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 timeC = vec2(cos(t), sin(t)) * 0.8;
  
  float h = fbm(uv * uScale, timeC);
  float scaledH = h * uLevels;
  float lineFrac = abs(fract(scaledH) - 0.5);
  float fw = max(fwidth(scaledH), 0.0001);
  float line = 1.0 - smoothstep(0.0, fw * 1.5, lineFrac);
  
  float audioKick = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  vec3 gold = vec3(1.0, 0.78, 0.25);
  vec3 cyan = vec3(0.1, 0.85, 1.0);
  vec3 col = mix(cyan, gold, smoothstep(0.35, 0.75, h));
  col *= line * (1.0 + audioKick * 2.0);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
