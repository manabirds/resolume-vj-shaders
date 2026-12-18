/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome & Mercury Surface",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uGloss", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }
float noise(vec2 p) {
  vec2 i = floor(p); vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0; float a = 0.5;
  for (int i = 0; i < 4; i++) { v += a * noise(p); p *= 2.02; a *= 0.5; }
  return v;
}

float height(vec2 p, vec2 tCircle) {
  vec2 q = vec2(fbm(p + tCircle), fbm(p + vec2(5.2, 1.3) - tCircle));
  return fbm(p + 1.8 * q + tCircle * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(loopProg), sin(loopProg));
  float bass = pow(clamp(uAudioBass + audioBass, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float eps = 0.015;
  float h = height(p, tCircle);
  float hx = height(p + vec2(eps, 0.0), tCircle);
  float hy = height(p + vec2(0.0, eps), tCircle);
  vec3 n = normalize(vec3((hx - h) / eps, (hy - h) / eps, -0.22));

  vec3 view = vec3(0.0, 0.0, -1.0);
  vec3 lightDir = normalize(vec3(tCircle.x * 0.7, tCircle.y * 0.7, -0.9));
  vec3 ref = reflect(view, n);

  float fresnel = pow(1.0 + dot(view, n), 3.0);
  float spec = pow(max(dot(ref, lightDir), 0.0), uGloss);

  vec3 iri = 0.5 + 0.5 * cos(6.28318 * (uIridescence * ref.y + vec3(0.0, 0.33, 0.67)));
  vec3 chrome = mix(vec3(0.85, 0.9, 0.95), iri, 0.6) * (spec * 1.5 + fresnel * 0.8);
  chrome += vec3(0.04, 0.05, 0.07) * (h * 1.5);
  chrome += spec * vec3(1.0) * (1.0 + bass * 1.5);

  gl_FragColor = vec4(chrome, 1.0);
}
