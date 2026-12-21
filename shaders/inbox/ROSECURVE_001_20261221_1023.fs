/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar Rose Lotus Mandala",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = fract(TIME * uSpeed / 8.0) * 6.2831853;
  float audioPulse = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);

  for (int i = 0; i < 5; i++) {
    if (float(i) >= uLayers) continue;
    float fi = float(i);
    float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
    float rot = theta + dir * t * (0.3 + fi * 0.15);

    float radius = (0.28 + fi * 0.08) * (1.0 + audioPulse * 0.25);
    float rose = radius * abs(cos(uPetals * rot * 0.5));
    float d = abs(r - rose);

    float glow = uGlow / max(d, 0.001);
    vec3 petalCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), fi * 0.25);
    petalCol = mix(petalCol, vec3(1.0, 0.85, 0.4), sin(rot * 2.0) * 0.5 + 0.5);

    col += petalCol * glow * 0.4;
  }

  // Black floor cut & tone-mapping
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
