/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c,-s,s,c); }

float heightMap(vec2 p, vec2 loopCirc) {
  float h = sin(p.x * 2.0 + loopCirc.x) * cos(p.y * 2.0 + loopCirc.y);
  vec2 w = vec2(sin(p.y * 3.0 + loopCirc.y * 1.5), cos(p.x * 3.0 + loopCirc.x * 1.5)) * warpStrength;
  p = rot(0.6) * (p + w);
  h += 0.5 * sin(p.x * 4.0 - loopCirc.y) * cos(p.y * 4.0 + loopCirc.x);
  h += 0.25 * sin(p.x * 8.0 + loopCirc.x * 2.0);
  return h;
}

vec3 rainbow(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67) + hueShift));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 loopCirc = vec2(cos(t), sin(t));
  
  vec2 p = uv * scale;
  float eps = 0.008;
  float hCenter = heightMap(p, loopCirc);
  float hR = heightMap(p + vec2(eps, 0.0), loopCirc);
  float hU = heightMap(p + vec2(0.0, eps), loopCirc);
  
  vec3 N = normalize(vec3((hR - hCenter) / eps, (hU - hCenter) / eps, 0.65));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);
  
  float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);
  float spec = pow(max(dot(R, normalize(vec3(0.6, 0.8, 1.0))), 0.0), 32.0);
  
  vec3 chrome = vec3(0.85, 0.9, 0.95) * (0.4 + 0.6 * (R.y * 0.5 + 0.5));
  vec3 irid = rainbow(R.x * 0.7 + R.y * 0.4 + fresnel * iridescence);
  
  float ribbon = smoothstep(-0.25, 0.6, hCenter);
  vec3 col = mix(vec3(0.01), chrome * irid + spec * 1.5, ribbon);
  col += fresnel * vec3(0.8, 0.9, 1.0) * glowIntensity * ribbon;
  
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
