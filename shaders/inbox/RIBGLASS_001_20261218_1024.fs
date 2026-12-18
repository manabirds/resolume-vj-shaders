/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 iridPalette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.0);

  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float ribNormalX = ribCoord * 2.0;
  float ribZ = sqrt(max(1.0 - ribNormalX * ribNormalX, 0.001));
  vec3 lensNormal = normalize(vec3(ribNormalX, 0.0, ribZ));

  float refractOffset = lensNormal.x * (uRefraction + midPulse * 0.12);
  vec2 sampleUv = uv + vec2(refractOffset, sin(uv.x * 3.0 + t) * 0.05);

  vec3 col = vec3(0.0);
  for(int i = 0; i < 3; i++) {
    float shift = float(i - 1) * 0.03 * uIridescence;
    float flow = sin(sampleUv.y * 4.0 + sampleUv.x * 2.0 + t + shift);
    flow += cos(length(sampleUv * 3.0) - t * 1.5);
    col[i] = iridPalette(flow * 0.35 + float(i) * 0.12)[i];
  }

  float spec = pow(max(dot(lensNormal, normalize(vec3(0.3, 0.4, 0.9))), 0.0), 20.0);
  col += vec3(spec * 0.65);
  col *= 0.85 + 0.15 * cos(uv.x * uRibs * 6.2831853);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
