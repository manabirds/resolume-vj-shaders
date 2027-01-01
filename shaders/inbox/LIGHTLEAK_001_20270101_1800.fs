/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Cinematic anamorphic light leaks and soft-focus bokeh flares wash across the frame in warm amber hues.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uStreakLength",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uWarmth",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    vec2 center = vec2(sin(t + fi * 1.5) * 0.5, cos(t * 0.7 + fi * 2.0) * 0.3);
    vec2 d = uv - center;
    d.x *= uStreakLength;
    
    float r = length(d);
    float streak = exp(-r * 4.0) + 0.1 / (abs(d.y) * 10.0 + 0.1);
    vec3 leakCol = mix(vec3(1.0, 0.5, 0.1), vec3(0.1, 0.6, 1.0), uWarmth);
    col += leakCol * streak * uGlow;
  }
  
  col += vec3(shapeAudio(uAudioMid) * 0.5);
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
