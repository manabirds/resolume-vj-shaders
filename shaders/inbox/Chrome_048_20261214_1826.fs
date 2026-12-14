/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "warpDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fresnelIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 48.0, "MIN": 10.0, "MAX": 90.0 }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

float heightField(vec2 p, vec2 cLoop) {
  vec2 q = p + cLoop * 0.4;
  float h = 0.0;
  float w = 1.0;
  for(int i = 0; i < 3; i++) {
    q = vec2(sin(q.y * 1.8 + cLoop.x) + cos(q.x * 1.4), cos(q.x * 1.8 - cLoop.y) - sin(q.y * 1.4));
    h += sin(dot(p, q * 0.8) * warpDensity + cLoop.x) * w;
    w *= 0.5;
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 cLoop = vec2(cos(tLoop), sin(tLoop));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.4 + 0.6 * audioBass);

  // Analytical Normal via Finite Differences
  vec2 eps = vec2(0.008, 0.0);
  float hC = heightField(uv, cLoop);
  float hX = heightField(uv + eps.xy, cLoop) - heightField(uv - eps.xy, cLoop);
  float hY = heightField(uv + eps.yx, cLoop) - heightField(uv - eps.yx, cLoop);
  vec3 normal = normalize(vec3(-hX, -hY, eps.x * 3.0));

  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refVec = reflect(-viewDir, normal);
  vec3 lightDir = normalize(vec3(cLoop.x, cLoop.y, 0.7));
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = clamp(dot(normal, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(normal, halfV), 0.0, 1.0), specularGloss) * (1.0 + beat * 0.6);
  float fresnel = pow(1.0 - clamp(dot(normal, viewDir), 0.0, 1.0), 3.0);

  // Thin-film Iridescent Spectrum
  vec3 rainbow = pal(refVec.y * 1.5 + hC * 0.3 + hueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 chrome = vec3(0.25, 0.28, 0.32) * (diff * 0.6 + 0.4) + mix(vec3(1.0), rainbow, iridescence) * fresnel * fresnelIntensity;
  chrome += vec3(spec * 1.5);

  // Negative space contrast vignette
  float edgeMask = smoothstep(1.3, 0.3, length(uv));
  vec3 finalCol = chrome * edgeMask;
  finalCol = finalCol / (1.0 + finalCol * 0.25);

  gl_FragColor = vec4(finalCol, 1.0);
}
