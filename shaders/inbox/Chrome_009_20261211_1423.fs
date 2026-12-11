/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "chromaSpread", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tint", "TYPE": "color", "DEFAULT": [0.85, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float mercuryHeight(vec2 uv, float t) {
  vec2 p = uv * warpScale;
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.8;
  
  // Domain warped fluid harmonics
  vec2 q = vec2(sin(p.x + tCirc.x), cos(p.y + tCirc.y));
  vec2 r = vec2(sin(p.y + q.x + tCirc.y), cos(p.x + q.y + tCirc.x));
  float h = sin(p.x + r.x * 2.0) * cos(p.y + r.y * 2.0);
  h += 0.5 * sin(2.0 * p.x + 3.0 * r.y + t);
  return h * 0.5 + 0.5;
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassBoost = audioBass * 0.3;

  // Analytical normal calculation via height gradient
  float eps = 0.006;
  float hC = mercuryHeight(p, tLoop);
  float hR = mercuryHeight(p + vec2(eps, 0.0), tLoop);
  float hU = mercuryHeight(p + vec2(0.0, eps), tLoop);
  vec3 normal = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 0.35 + bassBoost));

  // Spherical environment chrome reflection
  vec3 eye = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-eye, normal);
  
  // Iridescent Fresnel rainbow sheen
  float fresnel = pow(1.0 - max(dot(normal, eye), 0.0), 3.0);
  vec3 irid = 0.5 + 0.5 * cos(6.2831853 * (ref.y * 1.5 + vec3(0.0, 0.33, 0.67) + hueShift) * chromaSpread);

  // Specular high light & fluid shadow
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.75));
  float spec = pow(max(dot(ref, lightDir), 0.0), 32.0) * specularGlow;
  float deepShadow = smoothstep(0.2, 0.8, hC);

  vec3 chrome = mix(vec3(0.03, 0.04, 0.06), tint.rgb, deepShadow);
  chrome += irid * fresnel * 1.2 + vec3(1.0) * spec * 1.5;

  gl_FragColor = vec4(chrome, 1.0);
}
