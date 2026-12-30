/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Viscous domes of hyper-reflective liquid mercury bulge and coalesce across the entire canvas, catching crisp spherical studio reflections and iridescent thin-film Fresnel rims.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uViscosity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 thinFilmSpectrum(float pathDiff) {
  return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 fbmDomain(vec2 p, float t) {
  vec2 q = vec2(sin(p.y * 1.5 + t * 0.8), cos(p.x * 1.4 - t * 0.7));
  vec2 r = vec2(cos(p.x * 2.1 + q.y * 2.0 + t), sin(p.y * 2.2 + q.x * 1.9 - t));
  return r;
}

float heightField(vec2 p, float t, float visc) {
  vec2 w = fbmDomain(p * 0.8, t);
  vec2 pw = p + w * visc * 0.6;
  float h1 = sin(pw.x * 2.2 + t) * cos(pw.y * 2.4 - t);
  float h2 = sin(pw.y * 4.1 + pw.x * 1.8 + t * 1.3) * 0.45;
  float h3 = cos(length(pw) * 3.5 - t * 1.6) * 0.35;
  return h1 + h2 + h3;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float bass = shapeAudio(audioBass);

  vec2 p = uv * uScale;
  float eps = 0.005;
  float h0 = heightField(p, loopT, uViscosity);
  float hx = heightField(p + vec2(eps, 0.0), loopT, uViscosity);
  float hy = heightField(p + vec2(0.0, eps), loopT, uViscosity);
  vec3 n = normalize(vec3((hx - h0) / eps, (hy - h0) / eps, -0.65 - bass * 0.3));

  vec3 eye = vec3(0.0, 0.0, -1.0);
  vec3 ref = reflect(eye, n);

  float lightRad = uLightAngle * 6.2831853;
  vec3 lightDir = normalize(vec3(cos(lightRad), sin(lightRad), -0.75));
  float spec = pow(max(dot(ref, lightDir), 0.0), 32.0);
  float fresnel = pow(1.0 - max(dot(-eye, n), 0.0), 2.8);

  vec3 matcap = vec3(0.75, 0.82, 0.92) * (0.4 + 0.6 * ref.y) + vec3(0.2, 0.25, 0.35) * (0.5 - 0.5 * ref.z);
  vec3 irid = thinFilmSpectrum(ref.x * 1.8 + ref.y * 2.2 + fresnel * 1.5 + hueShift);

  vec3 col = matcap * 0.95 + irid * fresnel * uSheen * 1.4 + spec * vec3(1.0, 0.97, 0.92) * (1.2 + bass * 1.5);
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
