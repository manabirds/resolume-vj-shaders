/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Luminous 3D-projected Mobius strip topological ribbon with traveling energy pulses, bilateral mirror stepped geometric arches, and vertical edge-sweep pulses. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 mobiusPos(float u, float v, float twistFactor, float rotY, float rotX) {
  float halfAngle = 0.5 * u * twistFactor;
  float rad = 0.68 + v * cos(halfAngle);
  vec3 p = vec3(rad * cos(u), rad * sin(u), v * sin(halfAngle));
  float cy = cos(rotY), sy = sin(rotY);
  p.xz = vec2(cy * p.x + sy * p.z, -sy * p.x + cy * p.z);
  float cx = cos(rotX), sx = sin(rotX);
  p.yz = vec2(cx * p.y - sx * p.z, sx * p.y + cx * p.z);
  return p;
}

float mirrorArchPulse(vec2 uv, float loopAngle, float highGlint) {
  vec2 muv = vec2(abs(uv.x), uv.y);
  float stepLvl = floor(muv.x * 9.0) / 9.0;
  float archY = 0.60 - 0.75 * pow(max(stepLvl - 0.14, 0.0), 1.45);
  float archBand = exp(-abs(muv.y - archY) / max(fwidth(muv.y - archY), 0.0025) * 0.9);
  float sweepY = sin(loopAngle * 2.0 - muv.x * 3.0) * 0.44;
  float vertPulse = exp(-abs(muv.y - sweepY) * 11.0) * smoothstep(0.45, 0.80, muv.x);
  return (archBand * 0.55 + vertPulse * (0.7 + 0.8 * highGlint)) * smoothstep(0.36, 0.55, muv.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float rotY = loopAngle;
  float rotX = 0.55 + 0.35 * sin(loopAngle) + 0.4 * med;
  float width = uRibbonWidth * (1.0 + 0.25 * bass);
  float fw = max(fwidth(uv.x) + fwidth(uv.y), 0.003);

  vec3 accum = vec3(0.0);
  const int SAMPLES = 28;
  for (int i = 0; i < SAMPLES; i++) {
    float fi = float(i);
    float u0 = (fi / float(SAMPLES)) * TAU;
    float u1 = ((fi + 1.0) / float(SAMPLES)) * TAU;

    vec3 pA0 = mobiusPos(u0, -width, uTwist, rotY, rotX);
    vec3 pA1 = mobiusPos(u1, -width, uTwist, rotY, rotX);
    vec3 pB0 = mobiusPos(u0, width, uTwist, rotY, rotX);
    vec3 pB1 = mobiusPos(u1, width, uTwist, rotY, rotX);

    vec2 sA0 = pA0.xy * uScale / (2.35 - pA0.z);
    vec2 sA1 = pA1.xy * uScale / (2.35 - pA1.z);
    vec2 sB0 = pB0.xy * uScale / (2.35 - pB0.z);
    vec2 sB1 = pB1.xy * uScale / (2.35 - pB1.z);

    float dRailA = segDist(uv, sA0, sA1);
    float dRailB = segDist(uv, sB0, sB1);
    float dRib = segDist(uv, sA0, sB0);

    float depthFade = clamp(0.45 + 0.55 * (pA0.z + 0.9) * 0.5, 0.2, 1.2);
    float pulse = 0.45 + 0.85 * pow(0.5 + 0.5 * sin(u0 * 2.0 - loopAngle * 3.0), 4.0);

    float gRail = exp(-min(dRailA, dRailB) / fw * 0.65) + 0.35 * exp(-min(dRailA, dRailB) * 28.0) * uGlow;
    float gRib = exp(-dRib / fw * 0.85) * 0.55;

    vec3 railCol = mix(vec3(0.95, 0.18, 0.72), vec3(0.14, 0.88, 1.0), 0.5 + 0.5 * sin(u0 + loopAngle));
    accum += railCol * (gRail * pulse + gRib * (0.6 + 0.6 * high)) * depthFade;
  }

  float archVal = mirrorArchPulse(uv, loopAngle, high);
  vec3 archCol = mix(vec3(0.42, 0.16, 0.98), vec3(0.18, 0.90, 1.0), 0.5 + 0.5 * cos(loopAngle));
  vec3 col = accum * 0.42 + archCol * archVal * uGlow * (0.7 + 0.5 * bass);
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
