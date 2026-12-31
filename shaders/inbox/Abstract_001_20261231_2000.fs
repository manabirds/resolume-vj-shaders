/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Extremely saturated iridescent liquid ribbons twist and surge in a chaotic display of domain-warped neon aurora dynamics.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uWarp",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 4.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 p = uv * uScale;
  vec2 q = vec2(0.0);
  q.x = sin(p.x + tCircle.x) + cos(p.y);
  q.y = cos(p.y - tCircle.y) + sin(p.x);
  
  vec2 r = vec2(0.0);
  r.x = sin(p.x + q.x * uWarp + t);
  r.y = cos(p.y + q.y * uWarp - t);
  
  float f = dot(r, r);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = palette(f * 0.5 + uHueShift + t * 0.1,
                     vec3(0.5, 0.5, 0.5),
                     vec3(0.5, 0.5, 0.5),
                     vec3(1.0, 1.0, 1.0),
                     vec3(0.0, 0.33, 0.67));
                     
  col *= (1.5 + audioBoost * 1.5);
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
