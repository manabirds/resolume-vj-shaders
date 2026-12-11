/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic diamond facet reflections with chromatic dispersion",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "specularPunch", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.8 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if(d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioHigh * 0.5;
  
  vec2 p = uv * facetCount;
  vec3 v = voronoi(p, t);
  vec2 normal = normalize(v.yz + 1e-4);
  
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.6));
  vec3 col = vec3(0.0);
  
  for(int i = 0; i < 3; i++) {
    float shift = (float(i) - 1.0) * dispersion * (1.0 + beat);
    vec3 vr = voronoi(p + normal * shift, t);
    vec3 n = normalize(vec3(vr.yz, 0.4));
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
    float facetLine = smoothstep(0.04, 0.0, vr.x);
    col[i] = spec * specularPunch + facetLine * causticGlow;
  }
  
  col *= smoothstep(1.3, 0.3, length(uv));
  col += vec3(0.2, 0.4, 0.9) * pow(col.r, 2.0) * 0.5;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
