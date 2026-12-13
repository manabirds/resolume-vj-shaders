/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome & Mercury Slime Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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

float heightField(vec2 p, vec2 cT) {
  vec2 w1 = p * fluidScale + cT;
  vec2 w2 = p * (fluidScale * 1.5) - cT.yx;
  float h = sin(w1.x + sin(w1.y)) + cos(w1.y + cos(w1.x));
  h += 0.5 * sin(w2.x * 1.4 + cos(w2.y * 1.2));
  return h * 0.4;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 cTime = vec2(cos(loopAngle), sin(loopAngle)) * 1.2;

  float eps = 0.008;
  float hC = heightField(uv, cTime);
  float hR = heightField(uv + vec2(eps, 0.0), cTime);
  float hT = heightField(uv + vec2(0.0, eps), cTime);

  vec3 n = normalize(vec3((hC - hR) / eps, (hC - hT) / eps, 0.45));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 r = reflect(-v, n);

  vec3 lightDir = normalize(vec3(cTime.x, cTime.y, 0.8));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(r, lightDir), 0.0), specularPower);
  float fresnel = pow(1.0 - max(dot(n, v), 0.0), 3.0);

  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (r.xyx * 0.8 + vec3(0.0, 0.33, 0.67)));
  vec3 chrome = mix(tintColor.rgb * (diff * 0.5 + 0.2), rainbow, iridescence * (fresnel + 0.3));
  chrome += vec3(spec * 1.2) + fresnel * 0.6;

  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(chrome);
    chrome = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }

  gl_FragColor = vec4(chrome * glowIntensity, 1.0);
}
