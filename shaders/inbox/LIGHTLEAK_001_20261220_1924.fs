/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cinematic Anamorphic Light Leaks & Bokeh Flares Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioEnv = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 1.3;
  
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float freqX = 1.0 + fi * 0.25;
    float freqY = 1.5 - fi * 0.15;
    vec2 lightPos = vec2(sin(t * freqX + fi * 1.3) * 0.65, cos(t * freqY + fi * 0.8) * 0.4);
    
    vec2 d = uv - lightPos;
    vec2 streakD = vec2(d.x / (uStreakLength * 2.8), d.y * 3.5);
    float streak = exp(-length(streakD) * 9.0) * 1.5;
    
    float bokeh = smoothstep(0.28, 0.22, length(d)) * 0.35;
    float centerHalo = exp(-length(d) * 5.0) * 0.9;
    
    vec3 cCool = vec3(0.1, 0.5, 1.0);
    vec3 cWarm = vec3(1.0, 0.6, 0.2);
    vec3 nodeCol = mix(cCool, cWarm, clamp(uWarmth + sin(fi * 1.7 + t) * 0.3, 0.0, 1.0));
    nodeCol = 0.5 + 0.5 * cos(6.28318 * (hueShift + nodeCol + fi * 0.15));
    
    col += nodeCol * (streak + bokeh + centerHalo) * uGlow * (1.0 + audioEnv);
  }
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
