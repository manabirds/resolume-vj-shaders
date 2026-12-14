/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.25 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorTheme", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

vec3 voronoi(vec2 x, vec2 c) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr, mg;
  float md = 8.0;
  for(int j=-1; j<=1; ++j) {
    for(int i=-1; i<=1; ++i) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(c + 6.2831853 * o);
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
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  vec2 c = vec2(cos(loopAngle), sin(loopAngle));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float rCenter = length(uv);
  
  vec3 v = voronoi(uv * facetScale, c);
  float d = v.x;
  vec2 grad = v.yz;
  vec3 normal = normalize(vec3(grad * 1.8, 0.45));
  
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 lDir = normalize(vec3(c.x, c.y, 0.8));
  
  vec3 palA = vec3(0.1, 0.4, 0.9);
  vec3 palB = vec3(0.8, 0.2, 0.9);
  vec3 gemCol = mix(palA, palB, colorTheme + 0.3 * sin(d * 12.0 + hueShift * 6.2831853));
  
  vec3 refrR = refract(-view, normal, 0.65 - dispersion);
  vec3 refrG = refract(-view, normal, 0.65);
  vec3 refrB = refract(-view, normal, 0.65 + dispersion);
  
  float caustic = pow(1.0 - d, 4.0) * 1.5;
  float sparkle = pow(max(dot(reflect(-lDir, normal), view), 0.0), 32.0) * (1.2 + beat * 2.0);
  
  vec3 col = vec3(0.0);
  col.r = gemCol.r * caustic + refrR.x * 0.4;
  col.g = gemCol.g * caustic + refrG.y * 0.4;
  col.b = gemCol.b * caustic + refrB.z * 0.4;
  col += vec3(sparkle) * (1.0 + 0.5 * sin(loopAngle * 3.0));
  
  col *= glowIntensity * smoothstep(1.1, 0.2, rCenter);
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
