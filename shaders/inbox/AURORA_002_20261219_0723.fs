/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0,0.0)), hash21(i + vec2(1.0,0.0)), u.x),
             mix(hash21(i + vec2(0.0,1.0)), hash21(i + vec2(1.0,1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0, a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = p * vec2(2.1, 1.8) + vec2(1.3, 2.7);
    a *= 0.5;
  }
  return v;
}

vec3 auroraPalette(float t) {
  vec3 a = vec3(0.1, 0.4, 0.3);
  vec3 b = vec3(0.5, 0.5, 0.4);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.3, 0.6, 0.8) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 loopCirc = vec2(cos(t), sin(t)) * 0.8;
  
  float audio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  vec3 totalAurora = vec3(0.0);
  
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float xCoord = uv.x * (uScale + fi * 0.8) + loopCirc.x * (0.4 + fi * 0.2);
    float baseH = uHeight * (0.8 + fi * 0.3) + sin(uv.x * 2.5 + t + fi * 1.8) * 0.15;
    
    float curtainNoise = fbm(vec2(xCoord, uv.y * 0.25 + loopCirc.y * 0.3));
    float yDist = uv.y - (baseH - 0.3);
    
    float curtain = smoothstep(0.0, 0.1, yDist) * exp(-yDist * (3.0 + fi * 1.5)) * curtainNoise;
    vec3 c = auroraPalette(fi * 0.3 + curtainNoise * 0.5);
    totalAurora += c * curtain * (1.0 + audio * 0.8);
  }
  
  vec3 col = totalAurora * uIntensity;
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
