/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "baseTone", "TYPE": "color", "DEFAULT": [0.8, 0.85, 0.95, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.8, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float getFbmHeight(vec2 p, vec2 tCirc) {
  float h = 0.0;
  float scale = 2.2 * viscosity;
  for(int i = 0; i < 4; i++) {
    vec2 q = p * scale + tCirc * (float(i) * 0.35 + 0.5);
    float w = sin(q.x + cos(q.y * 1.3)) * cos(q.y - sin(q.x * 1.1));
    h += w / scale;
    scale *= 1.85;
    p = p.yx * 1.25 + vec2(0.3, -0.4);
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t)) * 1.2;

  float bass = audioBass * 0.3;
  float h0 = getFbmHeight(uv, tCirc);
  vec2 eps = vec2(0.003, 0.0);
  float hx = getFbmHeight(uv + eps.xy, tCirc);
  float hy = getFbmHeight(uv + eps.yx, tCirc);
  vec3 n = normalize(vec3((hx - h0) / eps.x, (hy - h0) / eps.x, 0.35 - bass));

  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 lightDir = normalize(vec3(tCirc.x * 0.8, tCirc.y * 0.8, 0.9));
  vec3 refl = reflect(-view, n);

  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(refl, lightDir), 0.0), 32.0) * specularGlow;
  float fresnel = pow(1.0 - max(dot(view, n), 0.0), 3.0);

  vec3 iridescentCol = 0.5 + 0.5 * cos(6.28318 * (refl.z * 1.5 + vec3(0.0, 0.33, 0.67) + hueShift));
  vec3 chrome = mix(baseTone.rgb * 0.15, baseTone.rgb, diff * 0.8);
  chrome += mix(accentColor.rgb, iridescentCol, iridescence) * (fresnel * 1.4);
  chrome += vec3(spec * 1.6);

  vec3 hsv = rgb2hsv(chrome);
  hsv.x = fract(hsv.x + hueShift);
  vec3 finalCol = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
