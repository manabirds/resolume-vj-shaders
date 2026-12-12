/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromeTint", "TYPE": "color", "DEFAULT": [0.85, 0.9, 0.98, 1.0] }
  ]
}*/
float heightField(vec2 p, float t) {
  float h = sin(p.x * 2.5 + t) * cos(p.y * 2.5 + t * 0.8);
  p += vec2(sin(p.y * 2.0 + t), cos(p.x * 2.0 - t)) * 0.45;
  h += 0.5 * sin(p.x * 4.0 - t * 1.5) * cos(p.y * 4.0 + t * 1.2);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.5 + 0.2);

  vec2 p = uv * 3.0 * warpStrength;
  float eps = 0.03;
  float hC = heightField(p, tLoop);
  float hR = heightField(p + vec2(eps, 0.0), tLoop);
  float hU = heightField(p + vec2(0.0, eps), tLoop);

  vec3 normal = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 1.2));
  vec3 viewDir = normalize(vec3(uv, 1.0));
  vec3 refl = reflect(-viewDir, normal);

  float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.7));
  float spec = pow(max(dot(refl, lightDir), 0.0), specularPower) * (1.2 + beat * 0.6);

  // Iridescent thin-film rainbow calculation
  float iriPhase = dot(normal, vec3(1.0, 1.0, 0.5)) * 4.0 + hueShift * 6.2831853 + tLoop;
  vec3 rainbow = 0.5 + 0.5 * cos(iriPhase + vec3(0.0, 2.0, 4.0));

  vec3 col = chromeTint.rgb * (0.15 + 0.3 * normal.z);
  col += mix(vec3(0.7), rainbow, iridescence) * fresnel;
  col += vec3(1.0) * spec;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
