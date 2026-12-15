/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome and Iridescent Mercury Slime",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "fresnelPow", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "envReflect", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float mercuryHeight(vec2 p, vec2 tCirc) {
  float h = sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
  p += vec2(sin(p.y * 3.0 + tCirc.y), cos(p.x * 3.0 + tCirc.x)) * 0.4;
  h += sin(p.x * 4.0 - tCirc.y * 1.5) * cos(p.y * 4.0 + tCirc.x * 1.5) * 0.5;
  h += sin(length(p) * 6.0 - atan(p.y, p.x) * 3.0) * 0.25;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  vec2 tCirc = vec2(cos(ang), sin(ang)) * 0.8;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * viscosity;
  float eps = 0.015;
  float h0 = mercuryHeight(p, tCirc);
  float hX = mercuryHeight(p + vec2(eps, 0.0), tCirc);
  float hY = mercuryHeight(p + vec2(0.0, eps), tCirc);

  vec3 n = normalize(vec3(-(hX - h0) / eps, -(hY - h0) / eps, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refVec = reflect(-viewDir, n);

  float fresnel = pow(1.0 - clamp(dot(n, viewDir), 0.0, 1.0), fresnelPow);
  vec3 envLight = 0.5 + 0.5 * cos(refVec.xyy * 4.0 + vec3(0.0, 1.5, 3.0) + ang);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (fresnel * 2.0 + vec3(0.0, 0.33, 0.67) + hueShift));

  vec3 chromeCol = mix(vec3(0.85, 0.90, 0.95) * envLight * envReflect, rainbow, iridescence * fresnel);
  chromeCol += vec3(1.0) * pow(clamp(dot(n, normalize(vec3(tCirc, 0.8))), 0.0, 1.0), 32.0) * 1.5;
  chromeCol *= (0.8 + beat * 0.4) * glowIntensity;

  chromeCol = chromeCol / (1.0 + chromeCol * 0.25);
  gl_FragColor = vec4(chromeCol, 1.0);
}
