/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "waveFrequency", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.95, 0.98, 1.0, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float heightMap(vec2 p, vec2 cT) {
  float h = sin(p.x * waveFrequency + cT.x * 2.0) * cos(p.y * waveFrequency + cT.y * 2.0);
  h += 0.5 * sin((p.x + p.y) * waveFrequency * 1.4 - cT.y * 1.5);
  return h * 0.4;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  vec2 cT = vec2(cos(loopT), sin(loopT));
  
  // Calculate 2.5D surface normal
  vec2 eps = vec2(0.005, 0.0);
  float hC = heightMap(uv, cT);
  vec3 norm = normalize(vec3(
    (heightMap(uv + eps.xy, cT) - hC) / eps.x,
    (heightMap(uv + eps.yx, cT) - hC) / eps.x,
    0.15
  ));
  
  // Spherical environment reflection
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, norm);
  
  // Glossy specular highlight
  vec3 lightDir = normalize(vec3(cT.x * 0.8, cT.y * 0.8, 0.9));
  float spec = pow(max(dot(refl, lightDir), 0.0), 32.0 / metallicRoughness);
  float fresnel = pow(1.0 - max(dot(norm, viewDir), 0.0), 3.0);
  
  // Thin-film iridescent rainbow sheen
  vec3 rainbow = 0.5 + 0.5 * cos(refl.y * 5.0 + loopT + vec3(0.0, 2.0, 4.0));
  
  vec3 chrome = vec3(0.12, 0.13, 0.15) + vec3(0.85) * spec + fresnel * 0.6;
  vec3 col = mix(chrome * tintColor.rgb, rainbow, iridescence * fresnel);
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col / (1.0 + col * 0.25), 1.0);
}
