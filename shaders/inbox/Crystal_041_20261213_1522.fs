/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "facets",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float k = 6.2831853 / facets;
  a = mod(a, k) - k * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float facetDist = abs(p.x * tCircle.x - p.y * tCircle.y);
  float sparkle = smoothstep(0.1, 0.0, facetDist) * (1.0 - r);
  
  vec3 col = vec3(0.0);
  vec3 gemColor = vec3(0.1, 0.8, 0.6) + 0.4 * vec3(sin(hueShift * 6.283), cos(hueShift * 6.283), 0.5);
  
  col += gemColor * (1.0 - r * 1.5);
  col += vec3(1.0, 0.9, 0.8) * sparkle * (2.0 + audioBass * 2.0);
  col *= glowIntensity;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
