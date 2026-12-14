/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome Silver Ribbons",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * (sin(p.x) * cos(p.y));
    p = p * 2.0 + vec2(1.7, 9.2);
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  vec2 tVec = vec2(cos(loopProgress * tau), sin(loopProgress * tau)) * 1.5;
  
  vec2 p = uv * fluidDensity;
  vec2 q = vec2(fbm(p + tVec), fbm(p - tVec));
  vec2 r = vec2(fbm(p + 4.0 * q + vec2(1.7, 9.2)), fbm(p + 4.0 * q + vec2(8.3, 2.8)));
  float h = fbm(p + 4.0 * r);
  
  // Analytical normals
  vec2 eps = vec2(0.01, 0.0);
  float hX = fbm(p + eps.xy + 4.0 * r) - fbm(p - eps.xy + 4.0 * r);
  float hY = fbm(p + eps.yx + 4.0 * r) - fbm(p - eps.yx + 4.0 * r);
  vec3 normal = normalize(vec3(-hX, -hY, 0.1));
  
  vec3 lightDir = normalize(vec3(tVec.x, tVec.y, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);
  
  float spec = pow(max(dot(refl, lightDir), 0.0), 32.0 * glossiness);
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
  
  vec3 chromeCol = vec3(0.8, 0.85, 0.9) * h;
  vec3 iridCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + refl.z * 10.0 + hueShift * tau);
  
  vec3 finalCol = mix(chromeCol, iridCol, fresnel) + spec;
  finalCol *= glowIntensity;
  
  gl_FragColor = vec4(finalCol, 1.0);
}
