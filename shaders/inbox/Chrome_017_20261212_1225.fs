/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime VJ visual with iridescent thin-film reflections.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "liquidScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "iridShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromeReflect", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

float noiseFBM(vec2 p, vec2 cT, vec2 sT) {
  float v = 0.0;
  float a = 0.55;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    v += a * sin(dot(p, vec2(1.2, 1.7)) + cT.x * 1.5 + sT.y * 1.2);
    p = rot * p * 2.02 + vec2(cT.y, sT.x) * 0.4;
    a *= 0.48;
  }
  return v;
}

float getHeight(vec2 p, vec2 cT, vec2 sT) {
  vec2 q = vec2(noiseFBM(p + vec2(0.0, 0.0), cT, sT),
                noiseFBM(p + vec2(4.2, 2.7), sT, cT));
  vec2 r = vec2(noiseFBM(p + warpStrength * q + vec2(1.7, 9.2), cT, sT),
                noiseFBM(p + warpStrength * q + vec2(8.3, 2.8), sT, cT));
  return noiseFBM(p + warpStrength * r, cT, sT);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + audioBass * 0.45);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 cT = vec2(cos(t), sin(t));
  vec2 sT = vec2(sin(t * 0.5), cos(t * 0.5));

  vec2 p = uv * (liquidScale + beatPulse * 0.3);
  float eps = 0.006;
  float h0 = getHeight(p, cT, sT);
  float hX = getHeight(p + vec2(eps, 0.0), cT, sT);
  float hY = getHeight(p + vec2(0.0, eps), cT, sT);

  vec3 n = normalize(vec3((h0 - hX) / eps, (h0 - hY) / eps, 0.85));
  vec3 view = normalize(vec3(-uv * 0.5, 1.0));
  vec3 ref = reflect(-view, n);

  // Iridescent thin-film chromatic split on normal orientation
  float iridIndex = dot(n, view) * 1.6 + h0 * 0.8 + iridShift + audioMed * 0.3;
  vec3 iridCol = pal(iridIndex, vec3(0.5, 0.5, 0.5), vec3(0.5, 0.5, 0.5), vec3(1.0, 1.0, 1.0), vec3(0.0, 0.33, 0.67));

  // Studio environment pseudo-reflection
  vec3 envLight = 0.5 + 0.5 * sin(ref * 3.5 + vec3(0.0, 1.2, 2.4));
  float fresnel = pow(clamp(1.0 - max(dot(n, view), 0.0), 0.0, 1.0), 3.0);
  float spec = pow(max(dot(ref, normalize(vec3(0.3, 0.6, 0.7))), 0.0), 24.0) * specularGloss;

  // Fluid threshold mask & liquid metallic core
  float mask = smoothstep(-0.4, 0.5, h0);
  vec3 col = mix(vec3(0.02, 0.02, 0.04), tintColor.rgb * (envLight * chromeReflect + iridCol * 0.65) + spec, mask);
  col += fresnel * (iridCol + vec3(0.4)) * mask * 0.85;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
