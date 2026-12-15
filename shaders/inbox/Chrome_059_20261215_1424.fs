/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float fbm(vec2 p, float t) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    v += a * sin(p.x * 2.1 + sin(p.y * 1.7 + t) + t * 0.5);
    p = rot * p * 2.02 + vec2(cos(t * 0.3), sin(t * 0.3));
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  vec2 st = uv * flowScale;
  // Domain warping
  vec2 q = vec2(fbm(st + vec2(0.0, 0.0), t), fbm(st + vec2(5.2, 1.3), t));
  vec2 r = vec2(fbm(st + 2.0 * q + vec2(1.7, 9.2) + vec2(cos(t), sin(t)) * 0.3, t),
                fbm(st + 2.0 * q + vec2(8.3, 2.8) - vec2(sin(t), cos(t)) * 0.3, t));
  
  float height = fbm(st + warpStrength * r, t * 1.2);
  
  // Surface normal approximation
  float eps = 0.02;
  float hx = fbm(st + warpStrength * r + vec2(eps, 0.0), t * 1.2);
  float hy = fbm(st + warpStrength * r + vec2(0.0, eps), t * 1.2);
  vec3 n = normalize(vec3((height - hx) / eps, (height - hy) / eps, 0.45 + 0.1 * beat));
  
  // Environment spherical reflection vector
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-view, n);
  
  // Thin-film iridescence rainbow bands
  float fresnel = pow(1.0 - max(dot(n, view), 0.0), 3.0);
  vec3 iriCol = 0.5 + 0.5 * cos(ref.x * 8.0 + ref.y * 8.0 + vec3(0.0, 2.0, 4.0) + hueShift * 6.2831853);
  
  // Metallic liquid chrome shading
  vec3 chrome = vec3(0.12, 0.14, 0.16) + pow(max(ref.y * 0.8 + ref.z * 0.6, 0.0), 16.0) * specularBoost * vec3(1.1, 1.15, 1.2);
  chrome += iriCol * fresnel * iridescence * 1.8;
  chrome += pow(max(dot(n, normalize(vec3(cos(t), 0.8, sin(t)))), 0.0), 32.0) * 0.7;
  
  gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}
