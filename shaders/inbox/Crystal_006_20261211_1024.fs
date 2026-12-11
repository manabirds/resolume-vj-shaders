/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "refractionIndex", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "specularColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.95, 1.0] }
  ]
}*/
vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  float mDist = 8.0;
  vec2 mPoint = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      vec2 delta = g + 0.5 + 0.4 * sin(t + 6.2831853 * o) - f;
      float d = dot(delta, delta);
      if (d < mDist) {
        mDist = d;
        mPoint = delta;
      }
    }
  }
  return vec3(sqrt(mDist), mPoint);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  float beatGlitter = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * facetDensity;
  vec3 v = voronoi(p, tLoop);
  float d = v.x;
  vec2 facetVec = v.yz;

  vec3 normal = normalize(vec3(facetVec, 0.45));
  vec3 lightDir = normalize(vec3(cos(tLoop) * 0.8, sin(tLoop) * 0.8, 0.6));
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + view);

  float spec = pow(max(dot(normal, halfV), 0.0), 45.0) * (1.0 + beatGlitter);
  float fresnel = pow(1.0 - max(dot(normal, view), 0.0), 3.0);

  vec3 refrR = refract(-view, normal, 1.0 - refractionIndex * (1.0 - dispersion * 0.2));
  vec3 refrG = refract(-view, normal, 1.0 - refractionIndex);
  vec3 refrB = refract(-view, normal, 1.0 - refractionIndex * (1.0 + dispersion * 0.2));

  float caustics = pow(1.0 - d, 4.0) * 1.5;
  vec3 facetCol = vec3(refrR.x + 0.5, refrG.y + 0.5, refrB.z + 0.5) * gemColor.rgb;

  vec3 col = facetCol * (0.4 + 0.6 * max(dot(normal, lightDir), 0.0));
  col += specularColor.rgb * spec * 2.0 * glowIntensity;
  col += gemColor.rgb * caustics * (0.8 + 0.5 * audioHigh);
  col += vec3(0.9, 0.95, 1.0) * fresnel * 0.8;

  float edge = smoothstep(0.08, 0.0, d) * 0.6;
  col += edge * specularColor.rgb;

  float vignette = smoothstep(1.3, 0.3, length(uv));
  col *= vignette;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
