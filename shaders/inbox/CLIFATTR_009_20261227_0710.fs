/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Clifford Strange Attractor analytic density filaments with multi-octave trigonometric domain warping and harmonic breathing [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 clifRot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 clifDomainWarp(vec2 q, float ph, float breath) {
  float amp = 0.09 + 0.06 * breath;
  q += amp * vec2(sin(q.y * 2.1 + ph), cos(q.x * 1.9 - ph));
  q += amp * 0.55 * vec2(cos(q.y * 4.3 - ph * 2.0), sin(q.x * 4.1 + ph * 2.0));
  q += amp * 0.25 * vec2(sin(q.x * 6.7 + q.y * 3.1 + ph), cos(q.y * 6.3 - q.x * 2.9 - ph));
  return q;
}

vec3 clifPalette(float t, float sparkle) {
  vec3 deepCyan = vec3(0.05, 0.72, 0.95);
  vec3 electricViolet = vec3(0.68, 0.22, 0.98);
  vec3 warmGold = vec3(1.0, 0.68, 0.28);
  vec3 base = mix(deepCyan, electricViolet, smoothstep(0.0, 0.65, t));
  return mix(base, warmGold, smoothstep(0.55, 1.0, t) * (0.65 + 0.35 * sparkle));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float drift = TIME * uSpeed * 0.78539816339;

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.0) * uAudioGain;

  float breath = 0.5 + 0.5 * sin(loopPhase) + bass * 0.85;
  vec2 flowUV = clifRot(0.25 * sin(loopPhase) + med * 0.55) * uv;
  vec2 p = clifDomainWarp(flowUV * (uScale * (1.0 - 0.08 * bass)), loopPhase + drift * 0.35, breath);

  float a = uParamA + 0.24 * sin(loopPhase + drift * 0.25);
  float b = uParamB + 0.22 * cos(loopPhase * 2.0 - drift * 0.2);
  float c = 1.12 + 0.28 * cos(loopPhase - 0.4 + med * 0.6);
  float d = 0.84 + 0.26 * sin(loopPhase + 0.9 - bass * 0.5);

  float density = 0.0;
  float contourSum = 0.0;
  float colorAccum = 0.0;
  const int ITER = 14;

  for (int i = 0; i < ITER; i++) {
    float fi = float(i) / float(ITER);
    vec2 nextP = vec2(
      sin(a * p.y) + c * cos(a * p.x),
      sin(b * p.x) + d * cos(b * p.y)
    );
    float trapDist = length(nextP - p * 0.42);
    float waveField = sin(trapDist * 4.8 - loopPhase + fi * 2.2);
    float isoGrad = max(fwidth(waveField), 1e-4);
    float filament = smoothstep(2.1, 0.15, abs(waveField) / isoGrad);
    float weight = exp(-trapDist * 1.45) * (1.0 - fi * 0.45);

    density += weight;
    contourSum += filament * weight;
    colorAccum += fi * weight;
    p = clifRot(0.08 * med) * nextP;
  }

  float normColor = clamp(colorAccum / max(density, 1e-4), 0.0, 1.0);
  float surge = 1.0 + bass * 1.6;
  float causticSpark = pow(clamp(contourSum * 0.65, 0.0, 1.5), 1.4) * (1.0 + high * 1.4);

  vec3 col = clifPalette(normColor, high) * (density * 0.34 * surge + causticSpark * 0.58) * uGlow;
  col += vec3(0.85, 0.95, 1.0) * causticSpark * 0.22 * uGlow;

  float edgeFade = smoothstep(0.95, 0.35, length(uv));
  col *= edgeFade;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
