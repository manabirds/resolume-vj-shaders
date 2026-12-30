/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A sharply faceted mineral gem spins slowly on oblique axes, splitting grazing light rays into brilliant prismatic RGB dispersion flairs across clean crystalline bevels.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.5 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(md, mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  mat2 rot = mat2(cos(t * 0.5), -sin(t * 0.5), sin(t * 0.5), cos(t * 0.5));
  vec2 p = rot * uv * uScale;
  
  vec3 v = voronoi(p, t);
  float audioMed = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
  
  float edge = v.x;
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 3; i++) {
    float offset = float(i) * uDispersion;
    vec3 vCh = voronoi(p + vec2(offset, -offset), t);
    float facet = smoothstep(0.0, 0.4, vCh.x) * (1.0 + audioMed);
    if (i == 0) col.r = facet;
    if (i == 1) col.g = facet;
    if (i == 2) col.b = facet;
  }
  
  col *= vec3(0.8, 1.2, 1.5);
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
