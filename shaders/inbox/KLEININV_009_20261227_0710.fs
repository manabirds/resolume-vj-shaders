/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kleinian Schottky circle-inversion hyperbolic limit set framing a center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 kleinRot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 kleinTrigWarp(vec2 q, float ph, float breath) {
  float w = 0.035 + 0.03 * breath;
  q += w * vec2(sin(q.y * 3.0 + ph), cos(q.x * 3.0 - ph));
  q += w * 0.5 * vec2(cos(q.y * 6.0 - ph * 2.0), sin(q.x * 6.0 + ph * 2.0));
  return q;
}

vec3 kleinSpectrum(float t, float pearl) {
  vec3 indigo = vec3(0.14, 0.28, 0.95);
  vec3 aqua = vec3(0.12, 0.88, 0.92);
  vec3 rosePearl = vec3(0.98, 0.58, 0.86);
  vec3 c = mix(indigo, aqua, 0.5 + 0.5 * sin(t * 4.2));
  return mix(c, rosePearl, clamp(pearl * 0.65 + 0.25 * cos(t * 7.5), 0.0, 1.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float spin = TIME * uSpeed * 0.78539816339;

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.0) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  float radialDist = length(uv);
  float centerMask = smoothstep(safeGap, safeGap + 0.08, radialDist);

  float breath = 0.5 + 0.5 * sin(loopPhase) + bass * 0.75;
  vec2 rotUV = kleinRot(spin * 0.35 + med * 0.45 + 0.18 * sin(loopPhase)) * uv;
  vec2 q = kleinTrigWarp(rotUV * uScale, loopPhase, breath);

  float dr = 1.0;
  float invCount = 0.0;
  vec2 c1 = vec2(0.86 + 0.08 * sin(loopPhase), 0.72 + 0.06 * cos(loopPhase));
  float r1Sq = 0.68 + 0.14 * bass;
  vec2 c2 = vec2(0.0, 1.18 + 0.08 * cos(loopPhase));
  float r2Sq = 0.52 + 0.10 * breath;

  const int MAX_INV = 18;
  for (int i = 0; i < MAX_INV; i++) {
    q = abs(q);
    if (q.x < q.y) {
      q = q.yx;
    }
    vec2 d1 = q - c1;
    float dd1 = max(dot(d1, d1), 1e-5);
    if (dd1 < r1Sq) {
      float k1 = r1Sq / dd1;
      q = c1 + d1 * k1;
      dr *= k1;
      invCount += 1.0;
    }
    vec2 d2 = q - c2;
    float dd2 = max(dot(d2, d2), 1e-5);
    if (dd2 < r2Sq) {
      float k2 = r2Sq / dd2;
      q = c2 + d2 * k2;
      dr *= k2;
      invCount += 0.65;
    }
  }

  float arcDist = abs(length(q - vec2(0.35, 0.35)) - (0.48 + 0.05 * sin(loopPhase))) / max(dr, 1e-4);
  float isoField = sin(arcDist * 42.0 - loopPhase * 2.0);
  float isoGrad = max(fwidth(isoField), 1e-4);
  float isoFilament = smoothstep(2.0, 0.1, abs(isoField) / isoGrad) * exp(-arcDist * 18.0);

  float aa = max(fwidth(arcDist), 1e-4);
  float lineCore = smoothstep(uLineWidth + aa, max(uLineWidth - aa, 0.0), arcDist);
  float halo = exp(-arcDist / max(uLineWidth * 2.2, 1e-4));

  float pearlShimmer = pow(clamp(lineCore + isoFilament * 0.85, 0.0, 1.0), 1.6) * (0.4 + high * 1.5);
  vec3 col = kleinSpectrum(invCount * 0.16 + loopPhase * 0.15, pearlShimmer);
  col *= (lineCore * 1.35 + halo * 0.65 + isoFilament * 0.55) * uGlow;
  col += vec3(0.95, 0.92, 1.0) * pearlShimmer * 0.45 * uGlow;

  float outerVig = smoothstep(1.02, 0.62, radialDist);
  col *= centerMask * outerVig;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
