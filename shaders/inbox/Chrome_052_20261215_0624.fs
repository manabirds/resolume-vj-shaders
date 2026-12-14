/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/
float fbm(vec2 p, vec2 tCircle) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * sin(p.x * 2.0 + tCircle.x + sin(p.y * 2.0 + tCircle.y));
    p = p * 2.0 + tCircle;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = (mod(TIME * speed, 8.0) / 8.0) * tau;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 st = uv * flowScale;
  float h1 = fbm(st, tCircle);
  float h2 = fbm(st + vec2(0.01, 0.0), tCircle);
  float h3 = fbm(st + vec2(0.0, 0.01), tCircle);
  
  vec3 normal = normalize(vec3((h1 - h2) * distortion * 10.0, (h1 - h3) * distortion * 10.0, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
  
  vec3 ref = reflect(-viewDir, normal);
  vec3 chrome = vec3(0.5) + 0.5 * cos(tau * (ref.xyx * 0.5 + hueShift + vec3(0.0, 0.33, 0.67) * iridescence));
  
  float spec = pow(max(ref.z, 0.0), 64.0 * glossiness) * 2.0;
  vec3 col = chrome * (0.6 + 0.4 * fresnel) + vec3(spec);
  col += audioMed * 0.2 * chrome;
  
  gl_FragColor = vec4(col, 1.0);
}
