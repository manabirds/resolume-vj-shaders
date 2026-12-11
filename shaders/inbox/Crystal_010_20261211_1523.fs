/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal & Diamond Facet VJ Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "sparkleRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lightDepth", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.0 }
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
  for (int j = -1; j <= 1; ++j) {
    for (int i = -1; i <= 1; ++i) {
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
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopTime = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 st = uv * (facetDensity + beatPulse * 0.8);
  vec3 v = voronoi(st, loopTime);
  vec2 dFv = vec2(dFdx(v.x), dFdy(v.x)) * 30.0;
  vec3 normal = normalize(vec3(-dFv, 1.0 - lightDepth));

  vec3 lightDir = normalize(vec3(cos(loopTime * 0.5), sin(loopTime * 0.5), 0.8));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);
  float spec = pow(max(dot(normal, halfVec), 0.0), 32.0);
  float edge = smoothstep(0.02, 0.08, v.x);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float offset = (float(i) - 1.0) * dispersion * 0.15;
    vec3 refNorm = normalize(normal + vec3(offset, -offset, 0.0));
    float diff = max(dot(refNorm, lightDir), 0.0);
    float facetTone = fract(dot(floor(st + v.yz), vec2(0.33, 0.67)) + hueShift);
    vec3 gemHue = hsv2rgb(vec3(facetTone + float(i) * 0.08, 0.85, 0.95));
    col[i] = diff * gemHue[i] * 0.75 + spec * gemHue[i] * 1.2;
  }

  float caustics = pow(1.0 - v.x, 3.5) * 1.5;
  col += caustics * hsv2rgb(vec3(hueShift + 0.5, 0.7, 1.0)) * glowIntensity;
  col *= (1.0 - edge * 0.3);
  col += spec * 0.8 * glowIntensity;

  vec3 finalColor = clamp(col, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, 1.0);
}
