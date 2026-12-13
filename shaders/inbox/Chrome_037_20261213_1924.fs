/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float fluidHeight(vec2 p, vec2 cT) {
  float h = sin(p.x + cT.x) * cos(p.y + cT.y);
  h += sin(p.x * 1.7 + cT.y * 1.4 + h * 1.5) * 0.5;
  h += cos(p.y * 2.2 - cT.x * 1.2 + h * 1.2) * 0.25;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = fract(TIME * speed / 8.0);
  vec2 cTime = vec2(cos(loopProg * 6.2831853), sin(loopProg * 6.2831853)) * 2.0;
  float bPulse = (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass) * 0.2;

  vec2 p = uv * fluidScale;
  // Domain warp for mercury fluid ribbons
  vec2 warp = vec2(fluidHeight(p, cTime), fluidHeight(p + vec2(4.3, 1.7), cTime)) * distortion;
  vec2 pWarped = p + warp * (1.0 + bPulse);

  // Analytical surface normal
  vec2 eps = vec2(0.008, 0.0);
  float hC = fluidHeight(pWarped, cTime);
  float hX = fluidHeight(pWarped + eps.xy, cTime) - hC;
  float hY = fluidHeight(pWarped + eps.yx, cTime) - hC;
  vec3 n = normalize(vec3(-hX, -hY, 0.06));

  // Spherical environment reflection
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, n);
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), 2.5);

  // Liquid chrome specular & rainbow thin-film sheen
  vec3 lightDir = normalize(vec3(cTime.x, cTime.y, 1.0));
  float spec = pow(max(dot(refl, lightDir), 0.0), 32.0);
  vec3 rainbow = hsv2rgb(vec3(fract(refl.z * 1.8 + hC * 0.4 + hueShift), 0.75, 1.0)) * iridescence;

  vec3 chrome = mix(vec3(0.12, 0.14, 0.18), vec3(0.92, 0.95, 1.0), refl.y * 0.5 + 0.5);
  chrome = chrome * tintColor.rgb + rainbow * fresnel * 1.4 + vec3(spec * 1.2);

  // Clean edge fade
  float edge = smoothstep(1.2, 0.0, length(uv));
  gl_FragColor = vec4(clamp(chrome * edge, 0.0, 1.0), 1.0);
}
