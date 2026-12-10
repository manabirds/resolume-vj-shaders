/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome with spherical iridescent reflections",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "sheenGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.95, 1.0, 1.0] }
  ]
}*/
float heightField(vec2 p, float t) {
  vec2 c = vec2(cos(t), sin(t));
  vec2 q = vec2(
    sin(p.x * 2.0 + c.x) + sin(p.y * 1.5 + c.y),
    cos(p.x * 1.8 - c.y) + cos(p.y * 2.2 + c.x)
  );
  float h = sin(q.x * 1.5 + p.y) * cos(q.y * 1.5 - p.x);
  h += 0.5 * sin((p.x + q.y) * 3.0 + t);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.25;

  vec2 p = uv * distortion;
  float eps = 0.02;
  float hCenter = heightField(p, tLoop);
  float hX = heightField(p + vec2(eps, 0.0), tLoop);
  float hY = heightField(p + vec2(0.0, eps), tLoop);

  vec3 N = normalize(vec3((hCenter - hX) / eps, (hCenter - hY) / eps, roughness * 1.5 + beat * 0.2));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);

  float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);
  vec3 envLight = 0.5 + 0.5 * sin(R * 4.0 + vec3(0.0, 1.5, 3.0) + tLoop);

  float spec = pow(max(dot(R, normalize(vec3(0.4, 0.6, 0.8))), 0.0), 28.0) * sheenGlow * 1.5;

  float rainbowH = fract(hueShift + R.y * 0.5 + hCenter * 0.3);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (rainbowH + vec3(0.0, 0.33, 0.67)));

  vec3 chrome = mix(tintColor.rgb * envLight, rainbow, fresnel * 0.75);
  chrome += vec3(spec);

  gl_FragColor = vec4(clamp(chrome, 0.0, 1.5), 1.0);
}
