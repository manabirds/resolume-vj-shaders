/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome & Mercury Slime",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heightMap(vec2 p, float t, float beat) {
  vec2 circ = vec2(cos(t), sin(t));
  float h1 = sin(p.x * 2.1 + circ.x) * cos(p.y * 1.9 + circ.y);
  float h2 = sin((p.x + p.y) * 2.8 + circ.y * 1.5 + beat);
  float h3 = cos(length(p * 2.0) - t * 2.0);
  return (h1 + h2 * 0.7 + h3 * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmp * (1.0 + audioBass);

  vec2 p = uv * fluidScale;

  // Compute Analytical 2.5D Normals
  float eps = 0.015;
  float hCenter = heightMap(p, tLoop, beat);
  float hX = heightMap(p + vec2(eps, 0.0), tLoop, beat);
  float hY = heightMap(p + vec2(0.0, eps), tLoop, beat);

  vec3 normal = normalize(vec3((hCenter - hX) / eps, (hCenter - hY) / eps, 1.2));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  // Orbiting chrome highlight light
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.8));
  vec3 halfVec = normalize(lightDir + viewDir);

  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(normal, halfVec), 0.0), 32.0);
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);

  // Environment reflection mapping
  vec3 ref = reflect(-viewDir, normal);
  float sheen = 0.5 + 0.5 * sin(ref.x * 4.0 + ref.y * 4.0 + tLoop);

  // Thin-film Iridescence
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (hueShift + normal.xyx * 0.7 + vec3(0.0, 0.33, 0.67)));

  vec3 silverBase = vec3(0.75, 0.8, 0.88) * (0.2 + 0.8 * diff);
  vec3 col = mix(silverBase, rainbow, iridescence * 0.65);
  col += spec * specularGain * vec3(1.0, 1.0, 1.0);
  col += fresnel * rainbow * specularGain * 1.2;

  // Liquid silhouette mask
  float liquidMask = smoothstep(-0.6, 0.2, hCenter);
  col *= liquidMask;
  col = col / (1.0 + col * 0.8);

  gl_FragColor = vec4(col, 1.0);
}
