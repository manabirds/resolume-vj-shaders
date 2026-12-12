/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "glitter", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "deepColor", "TYPE": "color", "DEFAULT": [0.75, 0.1, 0.9, 1.0] }
  ]
}*/
vec2 voronoiCell(vec2 p) {
  vec2 ip = floor(p);
  vec2 fp = fract(p);
  float minD = 8.0;
  vec2 minP = vec2(0.0);
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(vec2(dot(ip + g, vec2(12.9898, 78.233)), dot(ip + g, vec2(39.346, 11.135))) * 6.2831853) * 0.4 + 0.5;
      vec2 r = g + o - fp;
      float d = dot(r, r);
      if(d < minD) {
        minD = d;
        minP = r;
      }
    }
  }
  return minP;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.8;

  vec2 p = uv * scale + tCirc;
  vec2 cellOffset = voronoiCell(p);
  vec3 n = normalize(vec3(cellOffset, 0.35 + audioBass * 0.2));

  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 light = normalize(vec3(cos(t * 2.0) * 0.7, sin(t * 2.0) * 0.7, 1.0));

  // Specular facet glitter
  vec3 refl = reflect(-view, n);
  float spec = pow(max(dot(refl, light), 0.0), 40.0) * glitter * 2.0;

  // Chromatic refraction caustic
  float fR = length(voronoiCell(p + n.xy * dispersion));
  float fG = length(voronoiCell(p));
  float fB = length(voronoiCell(p - n.xy * dispersion));
  vec3 caustic = vec3(fR, fG, fB);
  caustic = pow(caustic, vec3(4.0)) * 2.5;

  float mask = smoothstep(0.85, 0.2, length(uv));
  vec3 col = mix(deepColor.rgb, gemColor.rgb, caustic.g) * caustic;
  col += vec3(spec);
  col *= mask;

  vec3 rainbow = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift + n.z));
  col = mix(col, col * rainbow * 1.4, 0.4);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
