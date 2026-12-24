/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Optical crystal caustics with trigonometric domain warping and chromatic dispersion",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - 1.0, 0.0, 1.0), c.y);
}

float causticField(vec2 p, float t, float off) {
  vec2 v = p;
  float f = 0.0;
  vec2 tc = vec2(cos(t), sin(t));
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    v += vec2(sin(v.y * 1.7 + tc.x + off), cos(v.x * 1.5 + tc.y + fi)) * uWarp / fi;
    f += sin(v.x * uScale + v.y * uScale + tc.y * fi);
  }
  return f * 0.25;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float aud = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  float dR = causticField(uv, t, -uDispersion * 2.0);
  float dG = causticField(uv, t, 0.0);
  float dB = causticField(uv, t, uDispersion * 2.0);

  float cr = pow(1.0 / (abs(dR) + 0.02), uGlow * 0.55);
  float cg = pow(1.0 / (abs(dG) + 0.02), uGlow * 0.55);
  float cb = pow(1.0 / (abs(dB) + 0.02), uGlow * 0.55);

  vec3 base = vec3(cr, cg, cb) * (0.08 + 0.12 * aud);
  vec3 tint = hsv2rgb(vec3(0.55 + hueShift, 0.75, 1.0));
  vec3 col = base * tint;
  col = col / (1.0 + col * 0.7);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
