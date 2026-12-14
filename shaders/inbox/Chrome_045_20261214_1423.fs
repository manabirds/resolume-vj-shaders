/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "specularGain", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float chromeHeight(vec2 p, vec2 tCirc) {
  float h1 = sin(p.x * 2.5 + tCirc.x) * cos(p.y * 2.5 + tCirc.y);
  vec2 warp = vec2(cos(p.y * 2.0 + tCirc.y * 1.2), sin(p.x * 2.0 + tCirc.x * 1.2));
  float h2 = sin(dot(p + warp, vec2(1.7, 1.3)) * 2.0 + tCirc.x);
  return (h1 + h2 * 0.7) * 0.5;
}

vec3 rainbowPalette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  
  vec2 p = uv * flowScale;
  float bass = (0.2 + 0.8 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0);
  p += vec2(bass * 0.08 * sin(t));
  
  float eps = 0.008;
  float hCenter = chromeHeight(p, tCirc);
  float hRight = chromeHeight(p + vec2(eps, 0.0), tCirc);
  float hUp = chromeHeight(p + vec2(0.0, eps), tCirc);
  
  vec3 n = normalize(vec3((hRight - hCenter) / eps, (hUp - hCenter) / eps, 0.35));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-vDir, n);
  
  float fresnel = pow(1.0 - max(dot(n, vDir), 0.0), fresnelPower);
  vec3 envReflect = vec3(0.65 + 0.35 * sin(ref.x * 5.0), 0.7 + 0.3 * cos(ref.y * 5.0), 0.85 + 0.15 * sin(ref.z * 4.0));
  vec3 iridCol = rainbowPalette(ref.z * 1.5 + hCenter * iridescence + hueShift);
  
  vec3 lDir = normalize(vec3(0.4, 0.6, 0.7));
  vec3 hDir = normalize(lDir + vDir);
  float spec = pow(max(dot(n, hDir), 0.0), 48.0) * specularGain;
  
  vec3 col = envReflect * 0.35 + iridCol * fresnel * 0.85 + vec3(1.0) * spec;
  col = col / (1.0 + col * 0.25);
  
  gl_FragColor = vec4(col, 1.0);
}
