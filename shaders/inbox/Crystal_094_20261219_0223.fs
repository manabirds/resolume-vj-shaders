/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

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
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  
  // Facet structure
  vec2 st = uv * facetScale;
  st += tCircle * 0.3;
  
  // Chromatic dispersion refract split
  vec3 col = vec3(0.0);
  vec3 lightDir = normalize(vec3(cos(lightAngle * 6.2831853 + t), sin(lightAngle * 6.2831853 + t), 1.0));
  
  for (int i = 0; i < 3; i++) {
    float chShift = float(i - 1) * dispersion;
    vec3 v = voronoi(st + uv * chShift, t * 0.5);
    vec3 norm = normalize(vec3(v.yz, 0.4));
    
    // Specular highlight
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfDir = normalize(lightDir + viewDir);
    float spec = pow(max(dot(norm, halfDir), 0.0), 32.0) * specularIntensity;
    
    // Caustic refraction pattern
    float caustic = pow(1.0 - v.x, 4.0) * causticGlow;
    
    // Hue dispersion
    vec3 gemColor = hsv2rgb(vec3(hueShift + float(i) * 0.333 + v.x * 0.2, 0.8, 0.9));
    col[i] = (caustic + spec) * gemColor[i];
  }
  
  // Audio reactivity & beat pulse
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;
  col *= (1.0 + audioBass * 0.6 + beat);
  
  // Edge masking for overlay compatibility
  float mask = smoothstep(0.8, 0.2, r);
  col *= mask;
  
  // Pure black floor cleanup
  col = max(vec3(0.0), col - 0.02);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
