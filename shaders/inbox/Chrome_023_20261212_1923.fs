/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
float fbmHeight(vec2 p, float t) {
  float h = 0.0;
  vec2 tCirc = vec2(cos(t), sin(t));
  h += sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
  p = p * 1.8 + tCirc * 0.5;
  h += 0.5 * sin(p.y * 3.0 - tCirc.y) * cos(p.x * 3.0 + tCirc.x);
  p = p * 2.1 - tCirc * 0.3;
  h += 0.25 * sin(p.x * 5.0 + p.y * 5.0 + tCirc.x);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  vec2 p = uv * flowScale;
  float eps = 0.015;
  float hCenter = fbmHeight(p, t);
  float hRight = fbmHeight(p + vec2(eps, 0.0), t);
  float hUp = fbmHeight(p + vec2(0.0, eps), t);

  vec3 normal = normalize(vec3((hCenter - hRight) / eps * viscosity, (hCenter - hUp) / eps * viscosity, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);

  // Thin-film Iridescent rainbow color
  float fresnel = pow(1.0 - max(0.0, dot(viewDir, normal)), 2.5);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (normal.z * 1.5 + vec3(0.0, 0.33, 0.67)));

  // Metallic chrome reflection
  vec3 lightDir = normalize(vec3(cos(t * 1.2), sin(t * 1.2), 0.7));
  float spec = pow(max(0.0, dot(refl, lightDir)), 32.0) * (1.2 + beat * 0.8);

  vec3 col = tintColor.rgb * (0.2 + normal.z * 0.5);
  col += rainbow * fresnel * iridescence * 1.5;
  col += vec3(1.0) * spec * specularPower;
  col *= smoothstep(1.3, 0.2, length(uv));

  gl_FragColor = vec4(col, 1.0);
}
