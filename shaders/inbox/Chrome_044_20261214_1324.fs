/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 45.0, "MIN": 10.0, "MAX": 90.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float getHeight(vec2 p, vec2 cT) {
  float h = 0.0;
  h += sin(p.x * 2.2 + cT.x * 2.0) * cos(p.y * 2.0 + cT.y * 2.0);
  h += 0.5 * sin(p.x * 4.1 - cT.y * 1.5 + h) * cos(p.y * 4.3 + cT.x * 1.5);
  h += 0.25 * sin(p.y * 8.2 + p.x * 6.1 + cT.x * 3.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  vec2 cT = vec2(cos(loopT), sin(loopT));
  
  vec2 p = uv * viscosity;
  float h0 = getHeight(p, cT);
  
  // Analytical normal calculation using finite differences
  vec2 eps = vec2(0.015, 0.0);
  float hx = getHeight(p + eps.xy, cT) - getHeight(p - eps.xy, cT);
  float hy = getHeight(p + eps.yx, cT) - getHeight(p - eps.yx, cT);
  vec3 N = normalize(vec3(-hx, -hy, 0.14));
  
  // Glossy lighting vectors
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 L = normalize(vec3(cos(loopT * 0.5), sin(loopT * 0.5), 0.75));
  vec3 H = normalize(L + V);
  
  float NdotV = clamp(dot(N, V), 0.0, 1.0);
  float NdotH = clamp(dot(N, H), 0.0, 1.0);
  float spec = pow(NdotH, specularPower) * (1.0 + audioMed * 0.6);
  float fresnel = pow(1.0 - NdotV, 3.5);
  
  // Spherical environment chrome reflection + Iridescent dispersion
  vec3 R = reflect(-V, N);
  vec3 irid = 0.5 + 0.5 * cos(6.2831853 * (hueShift + iridescence * R.z * 1.8 + vec3(0.0, 0.33, 0.67)));
  
  vec3 chrome = mix(vec3(0.85, 0.88, 0.95), irid, iridescence);
  vec3 col = chrome * (0.15 + 0.35 * max(0.0, dot(N, L)));
  col += vec3(1.0) * spec * 1.3;
  col += irid * fresnel * rimGlow;
  
  // Smooth edge mask against pure black background
  float mask = smoothstep(1.3, 0.4, length(uv));
  col *= mask;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
