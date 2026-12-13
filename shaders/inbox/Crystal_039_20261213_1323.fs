/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemTint", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "glitterGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.6 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float tLoop) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * vec2(cos(tLoop + 6.2831 * o.x), sin(tLoop + 6.2831 * o.y));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  vec3 v = voronoi(uv * cellDensity, tLoop);
  vec2 facetNorm = normalize(v.yz + vec2(0.0001));
  
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.6));
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 3; i++) {
    float offset = float(i - 1) * dispersion;
    vec3 vDisp = voronoi((uv + facetNorm * offset) * cellDensity, tLoop);
    float edge = smoothstep(0.4, 0.05, vDisp.x);
    vec3 n = normalize(vec3(vDisp.yz, 0.4));
    
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
    
    float channel = (diff * 0.6 + spec * 1.5) * edge;
    col[i] = channel;
  }
  
  col *= gemTint.rgb * 1.5;
  float sparkle = pow(v.x, 6.0) * glitterGlow * (1.0 + audioHigh * 1.5);
  col += vec3(sparkle);
  col *= smoothstep(1.3, 0.2, length(uv));
  
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
