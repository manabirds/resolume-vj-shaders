/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Undulating northern lights aurora curtains shimmer across the full frame, driven by layered multi-frequency noise functions.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0},
    {"NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7},
    {"NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = shapeAudio(uAudioMid);
  
  vec2 p = vec2(uv.x * uScale, uv.y * 0.2 + uHeight);
  float n = 0.0;
  float f = 1.0;
  float a = 1.0;
  
  for(int i = 0; i < 4; i++) {
    p += vec2(sin(t + p.y * f), cos(t - p.x * f)) * 0.3;
    n += sin(p.x * f + t) * cos(p.y * f - t) * a;
    f *= 1.8;
    a *= 0.5;
  }
  
  float curtain = smoothstep(-0.5, 1.0, n) * (1.0 - abs(uv.y)) * uIntensity;
  curtain *= (1.0 + audio * 1.5);
  
  vec3 col = vec3(0.0, 0.8, 0.4) * curtain * max(0.0, 1.0 - abs(uv.y * 2.0));
  col += vec3(0.1, 0.4, 0.9) * curtain * 0.5;
  
  gl_FragColor = vec4(col, 1.0);
}
