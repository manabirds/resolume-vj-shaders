/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Stretched anamorphic light ribbons and translucent bokeh aperture discs drift obliquely across the full frame, layering shifting color-temperature flares over soft optical bloom.",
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    vec2 center = vec2(
      sin(t * 0.5 + fi * 1.5) * 0.4,
      cos(t * 0.3 + fi * 2.1) * 0.3
    );
    vec2 p = uv - center;
    p.x *= uStreakLength;
    
    float d = length(p);
    float bokeh = smoothstep(0.3 + fi * 0.05, 0.0, d);
    float streak = exp(-abs(p.y) * 12.0) * exp(-abs(p.x) * 2.0);
    
    vec3 flareColor = mix(vec3(0.1, 0.5, 1.0), vec3(1.0, 0.6, 0.1), uWarmth + sin(fi + t) * 0.2);
    col += flareColor * (bokeh * 0.8 + streak * 1.5) * uGlow * (1.0 + audioBoost);
  }
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
