/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Interlocking crystalline shards refract background light into brilliant prismatic dispersion bands, casting dancing caustic web patterns across the geometry. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float voronoiEdge(vec2 p, float t) {
  vec2 n = floor(p), f = fract(p);
  float d1 = 8.0, d2 = 8.0;
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.4 * sin(t + 6.28 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
      float d = length(g + o - f);
      if(d < d1) { d2 = d1; d1 = d; } else if(d < d2) { d2 = d; }
    }
  }
  return d2 - d1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.1, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  uv *= uScale;
  float edge = voronoiEdge(uv, t);
  float caustic = pow(clamp(1.0 - edge, 0.0, 1.0), 3.0);
  
  vec3 col = vec3(
    sin(edge * 10.0 - t + hueShift * 6.28),
    sin(edge * 10.0 - t + hueShift * 6.28 + 2.09),
    sin(edge * 10.0 - t + hueShift * 6.28 + 4.18)
  ) * 0.5 + 0.5;
  
  col *= caustic * 2.0;
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col * alpha, alpha);
}
