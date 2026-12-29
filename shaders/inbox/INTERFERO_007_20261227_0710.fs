/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mach-Zehnder optical interferometer phase-shift fringes with dual-layer Z-parallax optical interference, 3-wavelength RGB chromatic dispersion, depth fog, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float TAU = 6.28318530718;

float evalFringeBand(float phaseDiff, float sharpPow) {
  float wave = 0.5 + 0.5 * cos(phaseDiff);
  float crest = pow(wave, sharpPow);
  float fw = max(fwidth(phaseDiff), 0.002);
  float nyquistDamp = 1.0 / (1.0 + fw * 0.45);
  return crest * nyquistDamp;
}

vec3 interferoPlane(vec2 p, float zDepth, float kDensity, float pathShift, float tiltAngle, float dispAmt) {
  vec2 src = vec2(0.18 * cos(tiltAngle * 0.7), 0.14 * sin(tiltAngle * 0.5));
  vec2 beamDir = vec2(cos(tiltAngle), sin(tiltAngle));

  float sphericalPhi = length(p - src) * kDensity;
  float planarPhi = dot(p, beamDir) * kDensity * 0.85 + pathShift;
  float baseDiff = sphericalPhi - planarPhi;

  vec3 lambdaRatio = vec3(1.0 - dispAmt * 0.14, 1.0, 1.0 + dispAmt * 0.14);
  float fR = evalFringeBand(baseDiff * lambdaRatio.r, 5.5);
  float fG = evalFringeBand(baseDiff * lambdaRatio.g, 5.5);
  float fB = evalFringeBand(baseDiff * lambdaRatio.b, 5.5);

  float depthFog = exp(-zDepth * 0.75) * exp(-max(0.0, length(p) - 0.65) * 1.15);
  return vec3(fR, fG, fB) * depthFog;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float tLoop = TIME * (TAU / 4.0) * uSpeed;
  float pathShift = tLoop + bass * 2.8;
  float tiltAngle = 0.65 * sin(tLoop * 0.5) + med * 0.85;
  float dispAmt = clamp(uDispersion + high * 0.55, 0.0, 1.4);

  vec3 planeFront = interferoPlane(uv, 0.0, uFringeDensity, pathShift, tiltAngle, dispAmt);
  vec2 uvRear = uv * 0.84 + vec2(0.03 * sin(tLoop), -0.025 * cos(tLoop));
  vec3 planeRear = interferoPlane(uvRear, 0.7, uFringeDensity * 0.82, -pathShift * 0.65, -tiltAngle + 1.1, dispAmt * 1.15);

  float zBeat = 0.68 + 0.32 * cos((planeFront.g - planeRear.g) * 4.5);
  vec3 frontTint = mix(vec3(0.06, 0.72, 1.0), vec3(0.88, 0.96, 1.0), planeFront.g);
  vec3 rearTint  = mix(vec3(0.32, 0.14, 0.88), vec3(0.08, 0.55, 0.95), planeRear.b);

  vec3 col = (planeFront * frontTint * zBeat + planeRear * rearTint * 0.52) * (0.45 + 0.75 * uGlow);
  col *= (1.0 + 0.35 * bass + 0.25 * high);

  float gap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(gap - 0.03, gap + 0.09, length(uv));
  float outerRim = smoothstep(0.98, 0.72, length(uv));
  col *= centerMask * outerRim;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
