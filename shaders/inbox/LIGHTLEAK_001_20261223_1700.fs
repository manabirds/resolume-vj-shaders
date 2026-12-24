/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cinematic anamorphic light leaks and bokeh flares.",
  "TYPE": "SOURCE",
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
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    float kick = shapeAudio(uAudioMid);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        vec2 pos = vec2(sin(t + fi * 1.5) * 0.4, cos(t * 0.7 + fi * 2.0) * 0.3);
        vec2 d = uv - pos;
        
        float streak = 1.0 / (abs(d.y) * 10.0 * uStreakLength + abs(d.x) * 2.0 + 0.1);
        float bokeh = 1.0 / (length(d) * 5.0 + 0.5);
        
        vec3 flareCol = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.6, 0.1), uWarmth);
        col += flareCol * (streak + bokeh) * 0.2 * uGlow * (1.0 + kick);
    }
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
