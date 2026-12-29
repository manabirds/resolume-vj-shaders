/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "ASTROLABE: Multi-axis gimbal celestial astrolabe rings with bilateral mirror stepped geometric arches and center-safe DJ logo protection. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uArchFrame", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 acesApprox(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioReact;
  float med = shapedFft(audioMed) * uAudioReact;
  float high = shapedFft(audioHigh) * uAudioReact;

  float gap = max(uCenterGap, 0.35);
  float rUV = length(uv);
  float centerMask = smoothstep(gap - 0.025, gap + 0.05, rUV);

  vec3 col = vec3(0.0);
  const int RINGS = 5;

  for (int i = 0; i < RINGS; i++) {
    float fi = float(i);
    float ringR = gap + 0.045 + fi * 0.068 + 0.015 * bass * sin(fi * 1.7 + loop8);
    float yaw = loop8 * (1.0 + mod(fi, 2.0)) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0) + tMotion * 0.45 * (fi + 1.0) * 0.25;
    float tilt = 0.32 + 0.22 * sin(loop8 + fi * 1.1) + 0.14 * bass;

    vec2 rp = rot2(yaw) * uv;
    rp.y /= max(cos(tilt), 0.35);
    float pr = length(rp);
    float pang = atan(rp.y, rp.x + 1e-6);

    float dRing = abs(pr - ringR);
    float aaRing = max(fwidth(dRing), 0.0016);
    float ringLine = smoothstep(0.003 + aaRing, 0.0, dRing) + exp(-dRing * 55.0) * 0.3 * uGlow;

    float tickZone = smoothstep(0.024, 0.0, abs(pr - ringR));
    float tickWave = cos(pang * (36.0 + fi * 12.0));
    float ticks = smoothstep(0.75, 0.96, tickWave) * tickZone * 0.65;

    float orbPhase = pang - loop8 * 2.0 - med * 2.4 - fi * 1.25;
    float orbArc = pow(max(0.5 + 0.5 * cos(orbPhase), 0.0), 6.0) * smoothstep(0.014 + aaRing, 0.0, dRing);

    float needleAng = mod(fi * 1.256 + loop8 + med * 1.2, 6.28318530718);
    float angDiff = abs(atan(sin(pang - needleAng), cos(pang - needleAng)));
    float pointer = smoothstep(0.04, 0.0, angDiff) * smoothstep(0.032, 0.0, abs(pr - (ringR - 0.02))) * (0.5 + 1.2 * high);

    vec3 toneA = mix(vec3(0.95, 0.72, 0.28), vec3(0.18, 0.85, 1.0), fi / 4.0);
    vec3 toneB = mix(vec3(0.28, 0.45, 1.0), vec3(1.0, 0.88, 0.55), 0.5 + 0.5 * sin(pang + loop8));
    col += toneA * (ringLine * 0.6 + ticks * 0.55);
    col += toneB * (orbArc * 1.1 + pointer * 0.95);
  }

  vec2 muv = vec2(abs(uv.x), uv.y);
  float stepX = floor(muv.x * 10.0) / 10.0;
  float archMetric = max(muv.x * 0.82 + 0.18 * stepX, abs(muv.y) * 0.74);
  float dArchA = abs(archMetric - (gap + 0.16));
  float dArchB = abs(archMetric - (gap + 0.28));
  float aaArch = max(fwidth(archMetric), 0.002);
  float archLine = smoothstep(0.004 + aaArch, 0.0, min(dArchA, dArchB));
  float sweepY = 0.65 * sin(loop8 * 2.0 + tMotion * 0.5);
  float edgePulse = exp(-abs(muv.y - sweepY) * 14.0) * smoothstep(gap + 0.08, gap + 0.32, muv.x);

  vec3 archCol = mix(vec3(0.15, 0.55, 1.0), vec3(1.0, 0.78, 0.35), clamp(edgePulse * 1.4, 0.0, 1.0));
  col += archCol * (archLine * 0.55 + edgePulse * 0.45 * smoothstep(0.03, 0.0, min(dArchA, dArchB))) * uArchFrame;

  col *= centerMask * uExposure;
  col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.45);
  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
