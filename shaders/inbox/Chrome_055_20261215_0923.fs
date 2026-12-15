/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "metalSmoothness", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 6.0 }
  ]
}*/
float mercuryHeight(vec2 uv, vec2 tc) {
  vec2 p = uv * 2.5;
  float h1 = sin(p.x * 2.1 + tc.x * 2.0) * cos(p.y * 1.8 + tc.y * 1.8);
  float h2 = sin((p.x + h1) * 3.0 - tc.y * 2.2) * cos((p.y - h1) * 2.7 + tc.x * 2.2);
  float h3 = sin(length(p + vec2(h2, h1)) * 3.5 - tc.x * 1.5);
  return (h1 + 0.7 * h2 + 0.4 * h3) * 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 tc = vec2(cos(t), sin(t));

  // Analytical 2.5D normal from height gradients (Fast 60fps+)
  vec2 eps = vec2(0.005, 0.0);
  float hc = mercuryHeight(uv * flowScale * 0.35, tc);
  float hx = mercuryHeight((uv + eps.xy) * flowScale * 0.35, tc);
  float hy = mercuryHeight((uv + eps.yx) * flowScale * 0.35, tc);
  vec3 N = normalize(vec3((hx - hc) / eps.x, (hy - hc) / eps.x, 0.35));

  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 L = normalize(vec3(tc.x * 0.6, tc.y * 0.6, 0.85));
  vec3 R = reflect(-V, N);

  // Specular Blinn-Phong highlight
  vec3 H = normalize(L + V);
  float NdotH = max(dot(N, H), 0.0);
  float spec = pow(NdotH, metalSmoothness);

  // Crisp Fresnel rim
  float NdotV = max(dot(N, V), 0.0);
  float fresnel = pow(1.0 - NdotV, fresnelPower);

  // Iridescent thin-film reflection simulation
  vec3 rainbow = 0.5 + 0.5 * cos(chromaSpread * (R.x * 3.5 + R.y * 2.5 + hueShift * 6.2831853) + vec3(0.0, 2.094, 4.188));

  // Dark mercury fluid base + shiny reflective coat
  vec3 baseChrome = mix(vec3(0.06, 0.08, 0.1), vec3(0.85, 0.9, 0.96), spec);
  vec3 col = mix(baseChrome, rainbow, fresnel * 0.85 + 0.15 * spec);
  col += vec3(0.9, 0.95, 1.0) * pow(spec, 1.8) * 1.2;

  // Beat reactive shimmer
  col += audioMed * 0.25 * rainbow;
  col = col / (1.0 + col * 0.2);
  gl_FragColor = vec4(col, 1.0);
}
