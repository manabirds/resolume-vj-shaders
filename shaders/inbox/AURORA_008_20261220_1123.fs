/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(17.1, 317.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

float anisoFBM(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for(int i = 0; i < 4; i++) {
    v += a * noise(vec2(p.x, p.y * 0.25));
    p *= 2.08;
    a *= 0.5;
  }
  return v;
}

vec3 palette(float t) {
  vec3 a = vec3(0.1, 0.5, 0.6);
  vec3 b = vec3(0.5, 0.5, 0.4);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  float midAudio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.01, 0.02, 0.04);
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float xCoord = uv.x * uScale + fi * 1.5 + tCirc.x * 0.5;
    float wave = sin(xCoord * 1.5) * uHeight + sin(xCoord * 3.2 + tCirc.y) * 0.1;
    float yDist = uv.y - wave + (fi - 1.5) * 0.2;
    if (yDist > 0.0) {
      float curtain = anisoFBM(vec2(xCoord, yDist * 12.0));
      float fade = exp(-yDist * 4.5);
      float beam = curtain * fade * uIntensity * (1.0 + midAudio * 1.5);
      vec3 layerCol = palette(yDist * 1.2 + fi * 0.2 + t * 0.1);
      col += layerCol * beam * 0.65;
    }
  }
  col *= glowIntensity;
  if (hueShift > 0.001) col = fract(col + hueShift);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
