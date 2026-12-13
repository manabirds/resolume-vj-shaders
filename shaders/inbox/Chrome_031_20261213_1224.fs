/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "waveScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "fresnelIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.95, 1.0, 1.0] }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

float heightMap(vec2 p, vec2 tCirc) {
  float h = 0.0;
  h += sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
  h += sin(p.x * 4.0 - tCirc.y * 1.5) * cos(p.y * 3.5 + tCirc.x * 1.5) * 0.5;
  h += sin(length(p) * 6.0 - tCirc.x * 2.5) * 0.35;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * waveScale;
  // Analytical 2.5D normal from height gradient
  float eps = 0.015;
  float hC = heightMap(p, tCirc);
  float hR = heightMap(p + vec2(eps, 0.0), tCirc);
  float hU = heightMap(p + vec2(0.0, eps), tCirc);

  vec3 normal = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 1.2));
  vec3 view = vec3(0.0, 0.0, 1.0);

  // Spherical environment map lookup
  vec3 ref = reflect(-view, normal);
  float fresnel = pow(1.0 - max(dot(view, normal), 0.0), 3.0) * fresnelIntensity;

  // Mercury metallic base & specular lighting
  vec3 lightDir = normalize(vec3(tCirc.x, tCirc.y, 1.0));
  float spec = pow(max(dot(ref, lightDir), 0.0), 40.0) * 1.8;
  float diffuse = max(dot(normal, lightDir), 0.0) * 0.35;

  // Thin-film rainbow iridescence
  vec3 rainbow = pal(dot(ref.xy, vec2(0.6, 0.8)) * 1.5 + hueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 metal = mix(vec3(0.7, 0.75, 0.82), rainbow, iridescence);

  vec3 col = tintColor.rgb * (metal * (0.3 + diffuse) + spec);
  col += rainbow * fresnel * (1.0 + beat * 0.8);
  col = mix(vec3(0.02, 0.02, 0.04), col, smoothstep(-0.8, 0.3, hC));

  col = clamp(col / (1.0 + col * 0.15), 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
