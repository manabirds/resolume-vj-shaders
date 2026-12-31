/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Cinematic anamorphic light streaks and glowing bokeh disks glide across the frame, bathing the visual field in warm chromatic flares.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float beat = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    vec2 center = vec2(
      sin(t * (0.5 + fi * 0.15) + fi * 1.5) * 0.5,
      cos(t * (0.4 + fi * 0.12) + fi * 2.1) * 0.3
    );
    vec2 d = uv - center;
    d.x *= (1.0 + uStreakLength * 2.0);
    float r = length(d);
    float bokeh = smoothstep(0.4, 0.0, r) * (0.5 + 0.5 * sin(fi));
    float streak = exp(-abs(d.y) * (15.0 / uStreakLength)) * exp(-abs(d.x) * 2.0);
    
    vec3 nodeColor = mix(
      vec3(0.1, 0.6, 1.0), 
      vec3(1.0, 0.5, 0.1) + vec3(0.2, 0.0, 0.5) * uWarmth,
      fract(fi * 0.38 + uWarmth)
    );
    
    col += nodeColor * (bokeh + streak * 1.5) * uGlow * (1.0 + beat * 1.5);
  }
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
