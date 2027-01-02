/*{
  "DESCRIPTION": "CHRONOGATE_001 - Transparent Layer 3 interlocking astronomical clockwork gate v3 hero shader with counter-rotating segmented arcs, harmonic tick rings, and sweeping radial beacons",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHRONOGATE", "L3", "hero"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorPrimary", "TYPE": "color", "DEFAULT": [0.10, 0.92, 1.0, 1.0] },
    { "NAME": "uColorSecondary", "TYPE": "color", "DEFAULT": [1.0, 0.72, 0.20, 1.0] },
    { "NAME": "uColorAccent", "TYPE": "color", "DEFAULT": [0.96, 0.24, 0.80, 1.0] }
  ]
}*/


float tau = 6.28318530718;


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float arcMask(float angle, float speed, float t, float segs, float duty) {
  float phase = fract((angle / tau) * segs + t * speed);
  float lead = smoothstep(0.0, 0.04, phase);
  float trail = 1.0 - smoothstep(duty - 0.04, duty, phase);
  return lead * trail;
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec2 p = uv * uScale;
  float r = length(p);
  float a = atan(p.y, p.x);


  float beat = 1.0 + 0.16 * uAudioLow;
  vec3 col = vec3(0.0);


  // Interlocking counter-rotating chronometer rings
  float ringLimit = clamp(uRingCount, 2.0, 8.0);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float activeMask = 1.0 - smoothstep(ringLimit - 0.5, ringLimit + 0.5, fi);
    float dir = (mod(fi, 2.0) < 0.5) ? 1.0 : -1.0;
    float baseR = (0.24 + fi * 0.145) * beat;
    float wobble = 0.014 * sin(a * (4.0 + fi * 2.0) + t * (1.2 + fi * 0.2) * dir);
    float dRing = abs(r - (baseR + wobble));


    float segs = 3.0 + fi * 2.0;
    float duty = 0.56 + 0.12 * sin(t * 0.65 + fi * 1.4);
    float mask = arcMask(a, (0.14 + 0.04 * fi) * dir, t, segs, duty);


    float core = exp(-dRing * 92.0);
    float halo = exp(-dRing * 20.0) * 0.42;


    vec3 ringCol = mix(uColorPrimary.rgb, uColorSecondary.rgb, 0.5 + 0.5 * sin(fi * 1.1 + t * 0.45));
    if (mod(fi, 3.0) > 1.5) {
      ringCol = mix(ringCol, uColorAccent.rgb, 0.55);
    }


    col += ringCol * (core * 1.45 + halo) * mask * activeMask;


    // Fine radial tick marks along each ring
    float tickPhase = abs(fract((a / tau) * (24.0 + fi * 8.0) + t * 0.08 * dir) - 0.5);
    float tickLine = exp(-tickPhase * 34.0);
    float tickBand = exp(-abs(r - baseR) * 28.0);
    col += mix(uColorSecondary.rgb, vec3(1.0), 0.35) * tickLine * tickBand * (0.22 + 0.28 * uAudioHigh) * activeMask;
  }


  // Sweeping gate hands (3 harmonic radial pointers)
  for (int h = 0; h < 3; h++) {
    float fh = float(h);
    float handAng = t * (0.45 - fh * 0.14) + fh * 2.0943951;
    vec2 hp = rot2(handAng) * p;
    float radialSpan = 1.0 - smoothstep(0.14, 0.96, hp.x);
    float forwardMask = smoothstep(-0.02, 0.02, hp.x);
    float dHand = abs(hp.y);
    float handCore = exp(-dHand * 120.0);
    float handGlow = exp(-dHand * 28.0) * 0.35;


    vec3 hCol = (h == 0) ? uColorSecondary.rgb : ((h == 1) ? uColorPrimary.rgb : uColorAccent.rgb);
    col += hCol * (handCore * 1.25 + handGlow) * radialSpan * forwardMask * (0.75 + 0.45 * uAudioMid);
  }


  // Orbiting luminous gate nodes
  for (int n = 0; n < 8; n++) {
    float fn = float(n);
    float orbitR = (0.38 + 0.12 * mod(fn, 4.0)) * beat;
    float orbitAng = fn * 0.78539816 + t * (0.52 + 0.08 * mod(fn, 3.0)) * ((mod(fn, 2.0) < 0.5) ? 1.0 : -1.0);
    vec2 nodePos = vec2(cos(orbitAng), sin(orbitAng)) * orbitR;
    float dNode = length(p - nodePos);
    float spark = exp(-dNode * 48.0) + exp(-dNode * 14.0) * 0.35;
    vec3 nCol = mix(uColorSecondary.rgb, uColorAccent.rgb, 0.5 + 0.5 * sin(fn * 1.5 - t * 0.8));
    col += nCol * spark * (0.85 + 0.65 * uAudioHigh);
  }


  // Inner aperture pulse ring
  float dInner = abs(r - 0.12 * beat);
  col += mix(uColorPrimary.rgb, vec3(1.0), 0.45) * (exp(-dInner * 85.0) * 1.3 + exp(-dInner * 18.0) * 0.35);


  // Final v3 exponential tone mapping + Layer 3 luma-based alpha on pure black background
  col *= uGlow * (0.94 + 0.28 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}