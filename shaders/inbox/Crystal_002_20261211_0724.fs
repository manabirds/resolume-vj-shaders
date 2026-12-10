/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal & Diamond Facet visual with RGB dispersion and specular caustics",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.75, 1.0, 1.0] },
    { "NAME": "accentGem", "TYPE": "color", "DEFAULT": [0.95, 0.3, 0.8, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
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
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.1 + 0.3 * audioBass);
  
  vec2 p = uv * facetScale;
  vec3 v = voronoi(p, t * 0.5);
  
  vec3 n = normalize(vec3(v.y, v.z, 0.25));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));
  
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * specularGlow;
  
  float edge = smoothstep(0.05, 0.0, v.x);
  
  vec3 col = vec3(0.0);
  float dispR = voronoi(p + n.xy * dispersion, t * 0.5).x;
  float dispG = v.x;
  float dispB = voronoi(p - n.xy * dispersion, t * 0.5).x;
  
  vec3 dispCol = vec3(dispR, dispG, dispB);
  vec3 gem = mix(gemColor.rgb, accentGem.rgb, 0.5 + 0.5 * sin(t + length(uv) * 3.0));
  
  col += gem * dispCol * (diff * 0.8 + 0.2);
  col += vec3(1.0) * spec * (1.0 + beat);
  col += vec3(0.9, 0.95, 1.0) * edge * 0.8;
  
  float centerVig = smoothstep(1.3, 0.3, length(uv));
  col *= centerVig;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
