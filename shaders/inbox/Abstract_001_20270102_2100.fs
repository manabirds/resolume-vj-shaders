/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Swirling neon plasma streams and iridescent fluid ribbons spiral inward in a vivid psychedelic aurora storm.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = TIME * uSpeed * 0.3;
  
  float spiral = log(max(r, 0.001)) * uTwist + theta + t;
  float wave = sin(spiral * 4.0 + sin(t * 2.0) * 2.0) * cos(r * 5.0 - t * 3.0);
  
  vec3 col = vec3(0.0);
  col += vec3(0.1, 0.6, 1.0) * abs(sin(spiral + wave));
  col += vec3(0.9, 0.1, 0.7) * abs(cos(spiral - wave));
  col += vec3(0.2, 1.0, 0.4) * smoothstep(0.5, 0.0, r);
  
  col *= uGlow * (1.0 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
