/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }
  ]
}*/
vec2 voronoi(vec2 p) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float md = 8.0;
  vec2 mId;
  for(int y=-1; y<=1; y++) {
    for(int x=-1; x<=1; x++) {
      vec2 g = vec2(float(x), float(y));
      vec2 o = vec2(sin(n.x+g.x), cos(n.y+g.y)) * 0.5 + 0.5;
      float d = length(g + o - f);
      if(d < md) { md = d; mId = n + g; }
    }
  }
  return mId;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  vec2 p = uv * uScale + vec2(cos(t), sin(t));
  vec2 cell = voronoi(p);
  
  vec3 col;
  col.r = sin(dot(cell, vec2(12.9898, 78.233)) + uDispersion) * 0.5 + 0.5;
  col.g = sin(dot(cell, vec2(12.9898, 78.233))) * 0.5 + 0.5;
  col.b = sin(dot(cell, vec2(12.9898, 78.233)) - uDispersion) * 0.5 + 0.5;
  
  col *= pow(1.0 - length(fract(p) - 0.5), 3.0) * 2.0;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
