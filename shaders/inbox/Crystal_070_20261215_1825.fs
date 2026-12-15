/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Diamond Facets with Dispersion",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "specularPow", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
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
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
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
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  vec2 p = uv * facetScale;
  vec3 v = voronoi(p, cycle);
  vec3 v2 = voronoi(p * 1.5 + vec2(sin(cycle), cos(cycle)) * 0.5, cycle * 1.3);
  
  vec3 norm = normalize(vec3(v.yz + v2.yz * 0.5, 0.4));
  vec3 lightDir = normalize(vec3(cos(cycle), sin(cycle), 0.8 + beat));
  
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  float spec = pow(max(dot(norm, halfDir), 0.0), specularPow);
  
  vec3 col = vec3(0.0);
  col.r = pow(v.x + dispersion * 2.0, 2.5) * 1.3 * diff + spec * 1.4;
  col.g = pow(v.x, 2.5) * 0.9 * diff + spec * 0.9;
  col.b = pow(v.x - dispersion * 2.0, 2.5) * 1.6 * diff + spec * 1.7;
  
  float edge = 1.0 - smoothstep(0.02, 0.08, v.x);
  col += vec3(0.3, 0.7, 1.0) * edge * 2.0;
  
  float mask = smoothstep(1.1, 0.2, length(uv));
  col *= mask * glowGain * (1.0 + beat * 0.5);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
