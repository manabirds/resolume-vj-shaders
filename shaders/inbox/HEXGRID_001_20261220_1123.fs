/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec4 hexCoords(vec2 uv) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(uv, r) - h;
  vec2 b = mod(uv - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = uv - gv;
  return vec4(gv, id);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  vec4 hc = hexCoords(uv * uScale);
  float d = hexDist(hc.xy);
  float border = smoothstep(uEdgeWidth, 0.005, abs(d - 0.48));

  float distOrigin = length(hc.zw) / uScale;
  float waveRadial = sin(distOrigin * 12.0 - t * 4.0);
  float waveDiag = sin(hc.z * 1.5 + hc.w * 2.0 - t * 3.0);
  float wave = mix(waveRadial, waveDiag, uWaveMode);
  float energy = pow(max(wave, 0.0), 4.0) * (1.0 + kick * 2.0);

  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colMagenta = vec3(1.0, 0.1, 0.8);
  vec3 col = border * mix(colCyan, colMagenta, sin(distOrigin * 4.0 + t) * 0.5 + 0.5) * (0.6 + energy * 2.0);
  col += step(0.42, d) * border * vec3(1.0) * kick * 0.5;
  col *= glowIntensity;

  if (hueShift > 0.001) col = fract(col + hueShift);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
