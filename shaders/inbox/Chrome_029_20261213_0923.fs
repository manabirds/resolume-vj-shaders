/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Y2K Liquid Chrome Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] }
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

float heightMap(vec2 p, vec2 tCirc) {
  float h = 0.0;
  vec2 q = p * viscosity;
  q += vec2(tCirc.x * 0.45, tCirc.y * 0.45);
  h += sin(q.x * 1.8 + sin(q.y * 2.2 + tCirc.x * 1.5)) * 0.4;
  h += cos(q.y * 2.4 + cos(q.x * 1.7 + tCirc.y * 1.5)) * 0.35;
  vec2 w = vec2(sin(q.y * 3.1 + tCirc.x), cos(q.x * 3.4 + tCirc.y));
  h += sin(length(q + w * 0.8) * 3.0 - tCirc.x * 2.0) * 0.25;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float eps = 0.005;
  float hC = heightMap(uv, tCirc);
  float hR = heightMap(uv + vec2(eps, 0.0), tCirc);
  float hU = heightMap(uv + vec2(0.0, eps), tCirc);
  vec3 N = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 0.45));
  
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);
  vec3 lightDir = normalize(vec3(tCirc.x * 0.6, tCirc.y * 0.6, 0.7));
  
  float diff = clamp(dot(N, lightDir) * 0.5 + 0.5, 0.0, 1.0);
  float spec = pow(clamp(dot(R, lightDir), 0.0, 1.0), 32.0 / metallicRoughness);
  float fresnel = pow(1.0 - clamp(dot(N, V), 0.0, 1.0), 3.0);
  
  // Iridescent spectrum
  vec3 irid = 0.5 + 0.5 * cos(6.2831853 * (R.z * 1.5 + vec3(0.0, 0.33, 0.67) + fresnel * 0.7));
  
  // Liquid chrome reflection base
  vec3 env = vec3(0.1, 0.12, 0.15) * (1.0 - fresnel);
  env += mix(tintColor.rgb * diff, irid, iridescence * fresnel);
  env += vec3(1.2, 1.25, 1.3) * spec;
  
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * audioBass;
  env += tintColor.rgb * pulse * 0.35;
  
  env = pow(env, vec3(contrast));
  vec3 hsv = rgb2hsv(env);
  hsv.x = fract(hsv.x + hueShift);
  vec3 finalCol = hsv2rgb(hsv);
  
  gl_FragColor = vec4(finalCol, 1.0);
}
