/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter blades with bilateral mirror architectural framing, stepped geometric arches, edge-sweep pulses, radial tick marks, and center-safe logo zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.9 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 48.0, "MIN": 12.0, "MAX": 96.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lowB = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  float midB = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
  float highB = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

  float loop8 = mod(TIME, 8.0) / 8.0;
  float rotAng = loop8 * TAU * max(floor(uSpeed + 0.5), 1.0) * 0.25 + TIME * 0.05 * uSpeed;

  vec2 p = uv / max(uScale, 0.25);
  float r = length(p);
  float theta = atan(p.y, p.x) + rotAng;

  float blades = floor(clamp(uBlades, 4.0, 16.0) + 0.5);
  float sector = TAU / blades;
  float aFold = mod(theta, sector) - 0.5 * sector;
  vec2 pFold = vec2(cos(aFold), sin(aFold)) * r;

  float openSafe = clamp(max(uOpenAmount, 0.35) + 0.09 * sin(loop8 * TAU * 2.0) + 0.14 * lowB, 0.35, 0.95);
  float bladeTilt = 0.42 + 0.22 * (1.0 - openSafe);
  vec2 bNorm = vec2(cos(bladeTilt), sin(bladeTilt));
  float sdBladeEdge = abs(dot(pFold, bNorm) - openSafe);
  float bladeSpan = smoothstep(openSafe * 0.92, openSafe + 0.06, r) * (1.0 - smoothstep(0.72, 0.85, r));

  float aa = max(fwidth(p.x) + fwidth(p.y), 0.0018);
  float bladeOutline = smoothstep(0.0055 + aa, 0.0008, sdBladeEdge) * bladeSpan;
  float bladeHalo = exp(-sdBladeEdge * 42.0) * 0.28 * uGlow * bladeSpan;

  float ticks = clamp(uTickDensity, 12.0, 96.0);
  float tickPhase = (theta / TAU) * ticks;
  float tickMask = smoothstep(0.16 + fwidth(tickPhase), 0.02, abs(fract(tickPhase) - 0.5));
  float majorTick = smoothstep(0.12, 0.02, abs(fract(tickPhase * 0.25) - 0.5));
  float tickBand = smoothstep(0.64, 0.66, r) * (1.0 - smoothstep(0.70 + 0.04 * majorTick, 0.72 + 0.04 * majorTick, r));
  float tickRim = smoothstep(0.004 + aa, 0.0006, abs(r - 0.63));

  vec2 mirrorP = vec2(abs(p.x), p.y);
  float stepArch = abs(max(mirrorP.x * 0.85, abs(mirrorP.y) * 0.62) - 0.58 - 0.05 * floor(fract(mirrorP.x * 6.0) * 2.0));
  float archLine = smoothstep(0.005 + aa, 0.0008, stepArch) * smoothstep(0.45, 0.62, mirrorP.x);
  float sweepPulse = pow(max(sin(mirrorP.y * 6.0 - loop8 * TAU * 2.0 + midB * 2.0), 0.0), 6.0);

  vec3 iceBlue = vec3(0.22, 0.88, 1.0);
  vec3 deepSapphire = vec3(0.12, 0.35, 0.95);
  vec3 coolWhite = vec3(0.92, 0.97, 1.0);

  vec3 col = mix(iceBlue, coolWhite, 0.4 + 0.5 * lowB) * (bladeOutline + bladeHalo);
  col += mix(deepSapphire, iceBlue, 0.5 + 0.5 * majorTick) * (tickMask * tickBand * (0.7 + 0.9 * highB) + tickRim * 0.75);
  col += mix(deepSapphire, coolWhite, sweepPulse) * archLine * (0.65 + 0.75 * sweepPulse) * uGlow;

  float centerSafe = smoothstep(0.35, 0.41, r);
  col *= centerSafe;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
