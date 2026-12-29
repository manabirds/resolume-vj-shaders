/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hyperbolic geodesic-folded 3D Mobius strip topological light ribbon with traveling pulses on pitch-black background",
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
const int SAMPLES = 28;

vec3 mobiusEval(float u, float v, float twistFactor, float rotY, float rotX) {
  float halfAngle = u * 0.5 * twistFactor;
  float radius = 0.62 + v * cos(halfAngle);
  vec3 p = vec3(radius * cos(u), radius * sin(u), v * sin(halfAngle));

  float cy = cos(rotY);
  float sy = sin(rotY);
  p.xz = vec2(cy * p.x + sy * p.z, -sy * p.x + cy * p.z);

  float cx = cos(rotX);
  float sx = sin(rotX);
  p.yz = vec2(cx * p.y - sx * p.z, sx * p.y + cx * p.z);
  return p;
}

vec3 projectMobius(vec3 p, float scaleVal) {
  float invZ = 1.0 / max(2.25 - p.z, 0.35);
  return vec3(p.xy * invZ * scaleVal * 1.45, invZ);
}

float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.00001), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = TIME * (TAU / 8.0);
  float speedStep = max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);
  float phase = loop8 * speedStep;

  float r2 = max(dot(uv, uv), 0.05);
  vec2 geoUv = mix(uv, uv / (r2 + 0.65), 0.24);
  float pxAA = max(fwidth(geoUv.x) + fwidth(geoUv.y), 0.0015);

  float rotY = phase;
  float rotX = 0.55 + 0.35 * sin(phase + med * 1.2);
  float twistVal = floor(uTwist + 0.5) + med * 0.35;
  float halfW = uRibbonWidth * (1.0 + bass * 0.45);

  vec3 accumCol = vec3(0.0);

  for (int i = 0; i < SAMPLES; i++) {
    float fi = float(i);
    float u0 = (fi / float(SAMPLES)) * TAU;
    float u1 = ((fi + 1.0) / float(SAMPLES)) * TAU;

    vec3 a0 = projectMobius(mobiusEval(u0, halfW, twistVal, rotY, rotX), uScale);
    vec3 a1 = projectMobius(mobiusEval(u1, halfW, twistVal, rotY, rotX), uScale);
    vec3 b0 = projectMobius(mobiusEval(u0, -halfW, twistVal, rotY, rotX), uScale);
    vec3 b1 = projectMobius(mobiusEval(u1, -halfW, twistVal, rotY, rotX), uScale);

    float dRailA = segDist(geoUv, a0.xy, a1.xy);
    float dRailB = segDist(geoUv, b0.xy, b1.xy);
    float dRib = segDist(geoUv, a0.xy, b0.xy);

    float depthA = 0.5 * (a0.z + a1.z);
    float depthB = 0.5 * (b0.z + b1.z);

    float pulseA = 0.45 + 0.55 * pow(0.5 + 0.5 * sin(u0 * 2.0 - phase * 2.0), 3.0);
    float pulseB = 0.45 + 0.55 * pow(0.5 + 0.5 * sin(u0 * 2.0 - phase * 2.0 + 3.14159), 3.0);

    float glowA = exp(-dRailA / (pxAA * 2.2)) + 0.0045 / (dRailA + 0.004);
    float glowB = exp(-dRailB / (pxAA * 2.2)) + 0.0045 / (dRailB + 0.004);
    float glowRib = exp(-dRib / (pxAA * 1.9)) * 0.55 + 0.0018 / (dRib + 0.005);

    vec3 railColA = mix(vec3(0.05, 0.85, 1.0), vec3(1.0, 0.88, 0.55), pulseA * 0.65);
    vec3 railColB = mix(vec3(0.45, 0.25, 1.0), vec3(1.0, 0.35, 0.78), pulseB * 0.7);
    vec3 ribCol = mix(vec3(0.18, 0.65, 1.0), vec3(0.85, 0.96, 1.0), high * 0.7);

    accumCol += railColA * glowA * depthA * (0.45 + pulseA * 0.75 + high * 0.5);
    accumCol += railColB * glowB * depthB * (0.45 + pulseB * 0.75 + high * 0.5);
    accumCol += ribCol * glowRib * 0.5 * (depthA + depthB) * (0.35 + bass * 0.8);
  }

  float perimShimmer = smoothstep(0.48, 0.95, length(uv)) * (0.2 + high * 0.9) * (0.5 + 0.5 * sin(atan(uv.y, uv.x) * 8.0 - phase * 2.0));
  vec3 col = accumCol * 0.34 * uGlow + vec3(0.25, 0.85, 1.0) * perimShimmer * 0.16;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
