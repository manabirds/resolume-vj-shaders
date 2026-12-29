/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Chladni 2D standing-wave resonance filaments folded through kaleidoscopic N-fold angular sectors around a pitch-black center logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float PI = 3.14159265359;
const float TAU = 6.28318530718;

vec2 kaleidoSector(vec2 uv, float folds, float rot) {
  float r = length(uv);
  float theta = atan(uv.y, uv.x) + rot;
  float sector = TAU / folds;
  theta = abs(mod(theta, sector) - 0.5 * sector);
  return vec2(cos(theta), sin(theta)) * r;
}

vec3 chladniAnalytic(vec2 p, float n, float m, float a, float b) {
  float npx = n * PI * p.x;
  float mpy = m * PI * p.y;
  float mpx = m * PI * p.x;
  float npy = n * PI * p.y;

  float f = a * sin(npx) * sin(mpy) + b * sin(mpx) * sin(npy);
  float dfdx = a * n * PI * cos(npx) * sin(mpy) + b * m * PI * cos(mpx) * sin(npy);
  float dfdy = a * m * PI * sin(npx) * cos(mpy) + b * n * PI * sin(mpx) * cos(npy);
  return vec3(f, dfdx, dfdy);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float sub = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5);
  float highShimmer = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  vec2 folded = kaleidoSector(uv, 8.0, loopAngle * 0.25) * uScale;

  float a = cos(loopAngle) + 0.35 * sub;
  float b = sin(loopAngle) - 0.35 * sub;
  float morph = 0.5 + 0.5 * sin(loopAngle);

  vec3 accum = vec3(0.0);
  const int HARMONICS = 3;
  for (int i = 0; i < HARMONICS; i++) {
    float fi = float(i);
    float n = mix(uModeN, uModeN + 1.0 + fi, morph * 0.45);
    float m = mix(uModeM, uModeM + 2.0 - fi * 0.5, (1.0 - morph) * 0.45);
    vec3 fg = chladniAnalytic(folded * (1.0 + 0.12 * fi), n, m, a, b);

    float gradDist = abs(fg.x) / max(length(fg.yz), 0.0001);
    float fw = max(fwidth(gradDist), 0.0015);
    float line = smoothstep(uLineWidth + fw, max(uLineWidth - fw, 0.0), gradDist);
    float halo = exp(-gradDist / max(uLineWidth * 1.4, 0.01));

    vec3 tone = mix(vec3(0.15, 0.92, 0.88), vec3(1.0, 0.68, 0.22), fi / float(HARMONICS - 1));
    accum += tone * (line * 1.2 + halo * (0.35 + 0.45 * highShimmer)) / (1.0 + 0.4 * fi);
  }

  float r = length(uv);
  float safeMask = smoothstep(uCenterGap - 0.02, uCenterGap + 0.06, r);
  float outerFade = smoothstep(1.15, 0.68, r);
  vec3 col = accum * safeMask * outerFade * (0.85 + 0.75 * sub);
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
