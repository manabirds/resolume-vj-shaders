/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "glitterRate", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  float m_dist = 8.0;
  vec2 m_point = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(t + 6.2831853 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453)) * 0.4 + 0.5;
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < m_dist) {
        m_dist = d;
        m_point = r;
      }
    }
  }
  return m_point;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.6;
  
  // Facet normals via Voronoi gradients
  vec2 p = uv * gemScale;
  vec2 vN = voronoi(p, loopT);
  vec3 norm = normalize(vec3(vN, 0.4));
  
  // Prismatic Chromatic Dispersion
  vec3 lightPos = vec3(cos(loopT), sin(loopT), 1.0);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  
  float refR = max(dot(reflect(-lightDir, norm + vec3(dispersion, 0.0, 0.0)), vec3(0.0, 0.0, 1.0)), 0.0);
  float refG = max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0);
  float refB = max(dot(reflect(-lightDir, norm - vec3(dispersion, 0.0, 0.0)), vec3(0.0, 0.0, 1.0)), 0.0);
  
  vec3 prism = vec3(
    pow(refR, 24.0),
    pow(refG, 24.0),
    pow(refB, 24.0)
  ) * 1.8 * glitterRate;
  
  // Sharp Caustic Rays
  float caustic = pow(1.0 - length(vN), 8.0) * (1.0 + beat * 1.5);
  
  // Center crystal mask to keep background pure black
  float mask = smoothstep(0.75, 0.25, length(uv));
  vec3 col = (gemColor.rgb * caustic + prism) * mask;
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  // Add/Screen overlay alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
