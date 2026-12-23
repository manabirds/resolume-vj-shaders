/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Expanding energy shockwave blasts [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (4.0 / 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float jag = sin(theta * 12.0 + t * 6.28) * cos(theta * 6.0) * uJaggedness;
  float kick = shapeAudio(uAudioLow) * 1.5;

  vec3 col = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    if (float(i) >= uWaves) continue;
    float cycle = fract(t * 0.35 + float(i) * 0.25);
    float blastR = cycle * 1.1;
    float fade = (1.0 - cycle) * smoothstep(0.0, 0.1, cycle);

    float distR = abs(r - blastR + jag - uDispersion);
    float distG = abs(r - blastR + jag);
    float distB = abs(r - blastR + jag + uDispersion);

    float ringR = exp(-distR * 85.0);
    float ringG = exp(-distG * 85.0);
    float ringB = exp(-distB * 85.0);

    vec3 blastCol = vec3(ringR, ringG, ringB) * fade;
    col += blastCol * (1.2 + kick);
    col += vec3(0.2, 0.7, 1.0) * pow(ringG, 2.0) * fade * 2.0;
  }

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = clamp(col, 0.0, 1.0);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
