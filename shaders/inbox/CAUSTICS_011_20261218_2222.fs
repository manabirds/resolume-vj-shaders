/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float causticsField(vec2 p, vec2 tCircle, float warp) {
  vec2 q = p;
  for(int i = 1; i <= 4; i++) {
    float fi = float(i);
    q += vec2(sin(q.y * uScale + tCircle.x * fi), cos(q.x * uScale + tCircle.y * fi)) * (warp / fi);
  }
  float d = sin(q.x) * cos(q.y);
  return pow(1.0 / (abs(d) + 0.01), uGlow) * 0.015;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  float tVal = (mod(TIME * uSpeed, 8.0) / 8.0 + phase) * 6.2831853;
  vec2 tCircle = vec2(cos(tVal), sin(tVal)) * (1.0 + audioKick * 0.5);
  
  vec2 p = uv * uScale;
  float disp = uDispersion * (1.0 + audioKick);
  
  float r = causticsField(p * (1.0 - disp), tCircle, uWarp);
  float g = causticsField(p, tCircle, uWarp);
  float b = causticsField(p * (1.0 + disp), tCircle, uWarp);
  
  vec3 col = vec3(r, g, b);
  vec3 baseHue = hsv2rgb(vec3(hueShift, 0.8, 1.0)) * primaryColor.rgb;
  col *= baseHue;
  
  col = clamp(col, 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
