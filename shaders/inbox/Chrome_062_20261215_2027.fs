/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome and Iridescent Mercury",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float chromeHeight(vec2 p, vec2 tCircle) {
  vec2 q = p * fluidScale;
  // Domain warped fluid motion with closed circle time
  vec2 warp1 = vec2(
    sin(q.y * 1.4 + tCircle.x * 2.0),
    cos(q.x * 1.2 + tCircle.y * 2.0)
  ) * viscosity;
  vec2 warp2 = vec2(
    cos((q.x + warp1.x) * 1.5 - tCircle.y * 1.5),
    sin((q.y + warp1.y) * 1.5 + tCircle.x * 1.5)
  ) * viscosity;
  
  float h = sin(q.x + warp2.x * 2.0) * cos(q.y + warp2.y * 2.0);
  h += sin(length(p + warp1 * 0.3) * 6.0 - tCircle.x * 3.0) * 0.4;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(loopAngle), sin(loopAngle));
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  // Gradient normal estimation
  float eps = 0.006;
  float hC = chromeHeight(uv, tCircle);
  float hR = chromeHeight(uv + vec2(eps, 0.0), tCircle);
  float hU = chromeHeight(uv + vec2(0.0, eps), tCircle);
  
  vec3 normal = normalize(vec3(
    (hC - hR) / eps,
    (hC - hU) / eps,
    0.45
  ));

  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refVec = reflect(-viewDir, normal);

  // Spherical Studio HDR environment reflection simulation
  vec3 lightDir1 = normalize(vec3(0.6 * tCircle.x, 0.6 * tCircle.y, 0.8));
  vec3 lightDir2 = normalize(vec3(-0.7, -0.5, 0.5));
  float spec1 = pow(max(dot(refVec, lightDir1), 0.0), 45.0) * 1.8;
  float spec2 = pow(max(dot(refVec, lightDir2), 0.0), 18.0) * 0.9;

  // Thin-film Iridescent rainbow shimmer
  float fresnel = pow(clamp(1.0 - dot(normal, viewDir), 0.0, 1.0), fresnelPower);
  float iriPhase = fract(dot(normal, vec3(1.0, 1.0, 0.5)) * 1.6 + fresnel * 2.0 + hueShift);
  vec3 rainbow = hsv2rgb(vec3(iriPhase, 0.85, 1.0));

  // Base liquid mercury tone
  vec3 baseChrome = mix(vec3(0.03, 0.04, 0.06), vec3(0.9, 0.94, 1.0), clamp(normal.z * 1.3, 0.0, 1.0));
  baseChrome += vec3(spec1 + spec2);
  baseChrome = mix(baseChrome, rainbow, fresnel * iridescence);

  // Specular rim bloom
  vec3 col = baseChrome * glowIntensity * (1.0 + beatPulse * 0.35);
  col = col / (1.0 + col * 0.3);

  gl_FragColor = vec4(col, 1.0);
}
