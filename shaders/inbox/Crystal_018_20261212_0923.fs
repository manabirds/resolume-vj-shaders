/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.5, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "dispersionPower", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetSharpness", "TYPE": "float", "DEFAULT": 36.0, "MIN": 10.0, "MAX": 64.0 }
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

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 r = g + 0.5 + 0.4 * sin(6.2831853 * o + vec2(cos(t), sin(t))) - f;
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
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  float centerMask = smoothstep(0.65, 0.2, length(uv));
  vec3 v = voronoi(uv * facetDensity, t);
  vec3 norm = normalize(vec3(v.y, v.z, 0.4));

  vec3 lp = vec3(cos(t) * 0.7, sin(t) * 0.7, 0.8);
  vec3 l = normalize(lp - vec3(uv, 0.0));
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(l + view);

  float spec = pow(max(dot(norm, h), 0.0), facetSharpness) * (1.2 + beat * 0.6);
  float caustic = pow(1.0 - v.x, 5.0) * 1.8;

  vec3 dispCol;
  dispCol.r = dot(norm, refract(view, norm, 1.0 + dispersionPower));
  dispCol.g = dot(norm, refract(view, norm, 1.0));
  dispCol.b = dot(norm, refract(view, norm, 1.0 - dispersionPower));
  dispCol = clamp(dispCol * 2.0, 0.0, 1.0);

  vec3 gemCol = hsv2rgb(vec3(fract(0.6 + hueShift + v.x * 0.4), 0.85, 1.0));
  vec3 col = (gemCol * caustic + dispCol * 0.7 + vec3(spec)) * centerMask;
  col += gemCol * (0.015 / (v.x + 0.02)) * sparkleGlow * centerMask * (1.0 + audioHigh * 0.6);
  col = col / (1.0 + col * 0.3);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
