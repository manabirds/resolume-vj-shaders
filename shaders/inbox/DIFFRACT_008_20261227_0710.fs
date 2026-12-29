/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating interference pattern with 3-wavelength RGB spectral dispersion, segmented DMX-style pixel chase pulses, multi-layer core+halo bloom, and center-safe dimming.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float fraunhoferChannel(vec2 p, float lambda, float slits, float sharp, float t) {
  float r = length(p);
  float ang = atan(p.y, p.x);
  float phiX = p.x * slits * 2.2 / lambda + t * 0.6;
  float phiY = p.y * slits * 2.2 / lambda - t * 0.6;
  float sincX = pow(abs(cos(phiX * 0.5)), sharp);
  float sincY = pow(abs(cos(phiY * 0.5)), sharp);

  float crossH = exp(-abs(p.y) * (24.0 + sharp * 0.9)) * sincX;
  float crossV = exp(-abs(p.x) * (24.0 + sharp * 0.9)) * sincY;
  float radialOrders = pow(max(cos(ang * 4.0) * 0.5 + 0.5, 0.0), 4.0) * pow(max(cos(r * slits * 2.8 / lambda - t), 0.0), sharp * 0.35);
  return (crossH + crossV + 0.55 * radialOrders) * exp(-r * 0.95);
}

vec3 prismPalette(float x) {
  vec3 cCyan = vec3(0.05, 0.95, 0.92);
  vec3 cEmerald = vec3(0.15, 0.95, 0.45);
  vec3 cMagenta = vec3(0.95, 0.22, 0.85);
  vec3 cGold = vec3(1.0, 0.78, 0.22);
  float t = fract(x);
  vec3 m1 = mix(cCyan, cEmerald, smoothstep(0.0, 0.33, t));
  vec3 m2 = mix(m1, cMagenta, smoothstep(0.33, 0.66, t));
  return mix(m2, cGold, smoothstep(0.66, 1.0, t));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lowB = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  float midB = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
  float highB = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

  float loop8 = mod(TIME, 8.0) / 8.0;
  float tAnim = loop8 * TAU * max(floor(uSpeed * 2.0 + 0.5), 1.0) + TIME * 0.12 * uSpeed;

  vec2 p = uv / max(uScale, 0.25);
  float disp = uDispersion * (1.0 + 0.65 * highB);
  float slits = clamp(uSlits, 2.0, 20.0);
  float sharp = clamp(uBeamSharpness, 4.0, 40.0);

  float dR = fraunhoferChannel(p, 1.0 + 0.26 * disp, slits, sharp, tAnim);
  float dG = fraunhoferChannel(p, 1.0, slits, sharp, tAnim);
  float dB = fraunhoferChannel(p, 1.0 - 0.22 * disp, slits, sharp, tAnim);

  float r = length(p);
  float cellId = floor(r * 26.0);
  float cellHash = hash11(cellId + floor(atan(p.y, p.x) * 4.0));
  float dmxWave = pow(max(sin(cellId * 0.65 - tAnim * 2.0 + cellHash * TAU + midB * 3.0), 0.0), 4.0);
  float dmxGate = smoothstep(0.08, 0.45, fract(r * 26.0)) * (0.45 + 0.95 * dmxWave);

  float aa = max(fwidth(p.x) + fwidth(p.y), 0.0018);
  float railX = smoothstep(0.007 + aa, 0.001, abs(p.y)) * exp(-abs(p.x) * 1.4);
  float railY = smoothstep(0.007 + aa, 0.001, abs(p.x)) * exp(-abs(p.y) * 1.4);
  float coreLaser = (railX + railY) * (1.1 + 1.4 * lowB);

  vec3 spectral = vec3(dR, dG, dB) * dmxGate * (1.0 + 1.25 * lowB + 0.6 * highB);
  vec3 haloBloom = prismPalette(r * 0.75 - loop8) * (dR + dG + dB) * 0.28 * uGlow;
  vec3 col = spectral + haloBloom + vec3(0.82, 0.96, 1.0) * coreLaser * (0.65 + 0.35 * uGlow);

  float dimMask = mix(1.0, smoothstep(0.18, 0.44, length(uv)), clamp(uCenterDim, 0.0, 1.0));
  col *= dimMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
