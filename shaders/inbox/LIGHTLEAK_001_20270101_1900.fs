/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vibrant amber and cyan anamorphic lens flares streak horizontally across the frame, punctuated by floating hexagonal bokeh disks drifting on gentle thermal currents.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5},
    {"NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  float posOffset = sin(t) * 0.3;
  
  float streak = 1.0 / (abs(uv.y - 0.1) * 15.0 + 0.1) * exp(-abs(uv.x - posOffset) * 2.0 / uStreakLength);
  col += mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.6, 0.1), uWarmth) * streak * uGlow * (1.0 + audio);
  
  float bokehPos = sin(t * 1.5) * 0.5;
  float bokeh = smoothstep(0.15, 0.0, length(uv - vec2(bokehPos, -0.2)));
  col += vec3(1.0, 0.8, 0.5) * bokeh * 1.5;
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
