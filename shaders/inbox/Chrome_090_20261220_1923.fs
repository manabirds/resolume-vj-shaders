/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }

float noise(vec2 p) {
  vec2 i = floor(p); vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), u.x),
             mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0; float a = 0.55; mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) { v += a * noise(p); p = rot * p * 2.02; a *= 0.5; }
  return v;
}

float heightField(vec2 p, vec2 loopVec) {
  vec2 q = vec2(fbm(p + loopVec), fbm(p + vec2(5.2, 1.3) - loopVec));
  vec2 r = vec2(fbm(p + 3.0 * q + vec2(1.7, 9.2) + loopVec.yx),
                fbm(p + 3.0 * q + vec2(8.3, 2.8) - loopVec.yx));
  return fbm(p + 3.2 * r * viscosity);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 loopVec = vec2(cos(t), sin(t)) * 0.8;
  
  float eps = 0.006;
  float h = heightField(uv * 2.2, loopVec);
  float hx = heightField(uv * 2.2 + vec2(eps, 0.0), loopVec);
  float hy = heightField(uv * 2.2 + vec2(0.0, eps), loopVec);
  vec3 n = normalize(vec3((h - hx) / eps, (h - hy) / eps, 0.42));
  
  vec3 rd = vec3(0.0, 0.0, -1.0);
  vec3 ref = reflect(rd, n);
  float fresnel = pow(1.0 - clamp(dot(-rd, n), 0.0, 1.0), 3.0);
  
  vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 0.85));
  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(ref, lightDir), 0.0, 1.0), 32.0) * specularBoost;
  
  vec3 iri = 0.5 + 0.5 * cos(6.28318 * (hueShift + iridescence * ref.y + vec3(0.0, 0.33, 0.67)));
  float audioEnv = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.5;
  
  vec3 chrome = mix(vec3(0.08), iri * tintColor.rgb, 0.85) * (diff * 0.7 + 0.3);
  chrome += spec * vec3(1.0, 1.0, 1.0) + fresnel * (iri + audioEnv);
  
  chrome = chrome / (chrome + vec3(0.85));
  gl_FragColor = vec4(chrome, 1.0);
}
