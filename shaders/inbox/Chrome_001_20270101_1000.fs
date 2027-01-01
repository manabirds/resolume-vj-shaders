/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer4 / Main Visual] Glossy viscous quicksilver fills the entire frame with undulating molten folds shaped by analytical FBM height normals, catching spherical studio reflections, razor Fresnel rims, and shifting thin-film iridescence.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "uFluidScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uViscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uFresnelPower", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(dot(hash2(i + vec2(0.0, 0.0)), f - vec2(0.0, 0.0)),
                 dot(hash2(i + vec2(1.0, 0.0)), f - vec2(1.0, 0.0)), u.x),
             mix(dot(hash2(i + vec2(0.0, 1.0)), f - vec2(0.0, 1.0)),
                 dot(hash2(i + vec2(1.0, 1.0)), f - vec2(1.0, 1.0)), u.x), u.y);
}

float heightField(vec2 p, float t) {
  vec2 q = vec2(noise(p + vec2(cos(t), sin(t)) * 0.4),
                noise(p + vec2(-sin(t), cos(t)) * 0.4));
  vec2 r = vec2(noise(p + 3.0 * q + vec2(0.2 * t, 0.3 * t)),
                noise(p + 3.0 * q + vec2(-0.3 * t, 0.2 * t)));
  float h = noise(p + 2.5 * r);
  h += 0.5 * noise(p * 2.0 - r * 1.5);
  return h * 0.5 + 0.5;
}

vec3 thinFilmSpectrum(float pathDiff) {
  return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.35;
  
  vec2 pos = uv * uFluidScale;
  float eps = 0.005;
  float hCenter = heightField(pos, t);
  float hRight  = heightField(pos + vec2(eps, 0.0), t);
  float hTop    = heightField(pos + vec2(0.0, eps), t);
  
  vec3 normal = normalize(vec3((hCenter - hRight) * uViscosity * (1.0 + kick),
                               (hCenter - hTop) * uViscosity * (1.0 + kick),
                               eps * 3.0));
                               
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-viewDir, normal);
  
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), uFresnelPower);
  float studioLight = pow(max(0.0, dot(ref, normalize(vec3(0.5, 0.7, 0.8)))), 28.0);
  studioLight += 0.4 * pow(max(0.0, dot(ref, normalize(vec3(-0.6, -0.4, 0.6)))), 14.0);
  
  vec3 rainbow = thinFilmSpectrum(ref.x * 1.5 + ref.y * 1.2 + hCenter * 2.0 + hueShift);
  vec3 baseChrome = mix(vec3(0.72, 0.76, 0.82), rainbow, uIridescence * fresnel);
  vec3 col = baseChrome * (0.35 + 0.65 * (ref.y * 0.5 + 0.5)) + vec3(studioLight * 2.2) + rainbow * fresnel * 1.4;
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
