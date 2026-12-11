/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemTone", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowAmount", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  vec2 mg, mr;
  float md = 8.0;
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 pt = g + 0.5 + 0.35 * sin(6.2831853 * o + vec2(cos(t), sin(t)));
      vec2 r = pt - f;
      float d = dot(r, r);
      if(d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(mr, md);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + sin(loopTime) * 0.2;
  vec2 p = vec2(cos(a), sin(a)) * r * facetDensity;
  
  vec3 cR = voronoiFacets(p * (1.0 + dispersion), loopTime);
  vec3 cG = voronoiFacets(p, loopTime);
  vec3 cB = voronoiFacets(p * (1.0 - dispersion), loopTime);
  
  vec3 N = normalize(vec3(cG.x, cG.y, 0.35 + 0.2 * beatPulse));
  vec3 L = normalize(vec3(cos(loopTime * 2.0), sin(loopTime * 2.0), 0.8));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);
  
  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(N, H), 0.0), 48.0) * sparkleIntensity;
  float caustic = pow(clamp(1.0 - cG.z * 1.5, 0.0, 1.0), 3.0) * 1.8;
  
  vec3 baseTone = mix(hsv2rgb(vec3(0.55 + hueShift, 0.8, 0.9)), hsv2rgb(vec3(0.85 + hueShift, 0.85, 0.95)), gemTone);
  vec3 color = vec3(cR.z * 0.9, cG.z, cB.z * 1.1) * baseTone * diff;
  color += vec3(0.8, 0.9, 1.0) * spec;
  color += baseTone * caustic * glowAmount;
  color *= smoothstep(1.3, 0.2, r); // Center vignette
  
  gl_FragColor = vec4(clamp(color, 0.0, 1.0), 1.0);
}
