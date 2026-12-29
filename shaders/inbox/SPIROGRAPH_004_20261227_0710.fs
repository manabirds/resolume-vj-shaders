/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Nested epitrochoid and hypotrochoid spirograph halo with 2.5D metallic normals, orbiting point light, and center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec2 spiroEval(vec2 p, float ratio, float ph, float breath, float safeInner) {
  float r = length(p);
  float theta = atan(p.y, p.x);
  float minD = 1e5;
  float relief = 0.0;
  const int HARMONICS = 6;

  for (int i = 0; i < HARMONICS; i++) {
    float fi = float(i);
    float lobe = ratio + fi * 1.0;
    float baseR = safeInner + 0.09 + fi * 0.055 + 0.025 * breath;
    float epi = 0.065 * cos(lobe * theta + ph * (1.0 + fi * 0.25));
    float hypo = 0.032 * sin((lobe - 2.0) * theta - ph * 1.5 + fi);
    float curveR = baseR + epi + hypo;
    float d = abs(r - curveR);
    minD = min(minD, d);
    relief += exp(-d * 68.0) * (1.0 - fi * 0.11);
  }
  return vec2(minD, relief);
}

vec3 thinFilmHue(float ndotv, float ph) {
  vec3 shift = vec3(0.0, 0.33, 0.67);
  return 0.5 + 0.5 * cos(6.2831853 * (ndotv * 1.85 + ph * 0.25 + shift));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float drift = TIME * uSpeed * 0.78539816339;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  vec2 p = uv / max(uScale, 0.35);
  float ratio = floor(uHarmonicRatio + 0.5);
  float lobePhase = loopPhase + drift * 0.6 + med * 1.8;

  vec2 c0 = spiroEval(p, ratio, lobePhase, bass, safeGap);
  float eps = 0.0035;
  vec2 cx = spiroEval(p + vec2(eps, 0.0), ratio, lobePhase, bass, safeGap);
  vec2 cy = spiroEval(p + vec2(0.0, eps), ratio, lobePhase, bass, safeGap);

  vec3 normal = normalize(vec3((c0.y - cx.y) * 0.65, (c0.y - cy.y) * 0.65, 0.025));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 lightPos = vec3(0.75 * cos(loopPhase), 0.75 * sin(loopPhase), 0.55);
  vec3 lightDir = normalize(lightPos - vec3(p, c0.y * 0.08));
  vec3 halfVec = normalize(lightDir + viewDir);

  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(normal, halfVec), 0.0), 42.0);
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);

  float aa = max(fwidth(c0.x), 1e-4);
  float width = 0.008 + 0.006 * high;
  float coreLine = smoothstep(width + aa, max(width - aa, 0.0), c0.x);
  float tubeGlow = exp(-c0.x * 48.0);

  vec3 iridescence = thinFilmHue(dot(normal, viewDir) + c0.y * 0.35, loopPhase);
  vec3 metallicCol = iridescence * (0.35 + 0.85 * diff) + vec3(1.0, 0.94, 0.86) * spec * 1.5;
  metallicCol += mix(vec3(0.25, 0.85, 1.0), vec3(0.95, 0.42, 0.92), fresnel) * fresnel * 1.2;

  float centerMask = smoothstep(safeGap, safeGap + 0.06, length(uv));
  float outerMask = smoothstep(1.05, 0.72, length(uv));
  vec3 col = metallicCol * (coreLine * 1.25 + tubeGlow * 0.75) * uGlow * centerMask * outerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
