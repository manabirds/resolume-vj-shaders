/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vibrant domain-warped plasma vortexes spiral outward in high-saturation liquid ribbons with intense color contrast.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uSwirl",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  th += uSwirl * sin(r * 3.0 - t);
  vec2 p = vec2(r * cos(th), r * sin(th));
  
  float f = sin(p.x * 5.0 + t) + cos(p.y * 5.0 - t);
  vec3 col = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + f * 3.14159 + audioBass + uAudioLow);
  
  col *= smoothstep(1.5, 0.2, r);
  gl_FragColor = vec4(col, 1.0);
}
