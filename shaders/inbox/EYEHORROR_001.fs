/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "EYEHORROR_001: Wall of Watching Eyes with an infinite asynchronously blinking grid of crimson and bone-white eyes whose slitted pupils dart and stare toward the viewer, surrounded by twitching vein membranes, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["EYEHORROR", "HORROR", "ORGANIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Blink Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGridScale", "LABEL": "Eye Density", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uGlowGain", "LABEL": "Blood Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (uGridScale - uAudioBass * 0.42);
  float row = floor(p.y);
  p.x += mod(row, 2.0) * 0.5;
  vec2 cid = floor(p);
  vec2 f = fract(p) - 0.5;
  float rnd = hash21(cid + 9.3);

  // Asynchronous blinking cycle per eye
  float blinkPhase = fract(t * (0.28 + rnd * 0.45) + rnd);
  float openAmt = smoothstep(0.0, 0.08, blinkPhase) * smoothstep(0.92, 0.78, blinkPhase);
  float lidH = 0.24 * max(openAmt, 0.04);
  float curve = max(0.0, 1.0 - (f.x * f.x) / 0.19);
  float lidY = lidH * sqrt(curve);
  float inEye = smoothstep(lidY + 0.015, lidY - 0.015, abs(f.y)) * step(abs(f.x), 0.44);

  // Darting gaze directed loosely toward center + twitch jitter
  vec2 lookDir = -normalize(uv + vec2(0.0001)) * 0.07 + vec2(sin(t * 2.2 + rnd * 12.0), cos(t * 1.7 + rnd * 9.0)) * 0.03 * (0.4 + uAudioHigh);
  vec2 ip = f - lookDir;
  float ir = length(ip);
  float iris = smoothstep(0.15, 0.13, ir);
  // Slitted vertical demon pupil
  float slit = smoothstep(0.038 + 0.015 * uAudioBass, 0.020, abs(ip.x)) * smoothstep(0.125, 0.09, abs(ip.y));

  vec3 darkFlesh = vec3(0.09, 0.012, 0.016);
  vec3 sclera = vec3(1.18, 1.04, 0.88);
  vec3 bloodIris = vec3(1.58, 0.14, 0.12);
  vec3 rimRed = vec3(1.42, 0.18, 0.16);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Twitching nerve veins on sclera
  float veins = smoothstep(0.85, 0.98, sin(atan(ip.y, ip.x) * 18.0 + ir * 14.0)) * smoothstep(0.14, 0.34, ir);
  vec3 eyeCol = mix(sclera, vec3(0.95, 0.12, 0.10), veins * 0.65);
  eyeCol = mix(eyeCol, bloodIris, iris);
  eyeCol = mix(eyeCol, vec3(0.01), slit);
  eyeCol += vec3(1.55) * exp(-length(ip - vec2(0.04, 0.045)) * 28.0) * hiBoost;

  vec3 col = mix(darkFlesh, eyeCol, inEye);
  float lidEdge = (1.0 - smoothstep(0.0, px * uGridScale * 2.0 + 0.022, abs(abs(f.y) - lidY))) * step(abs(f.x), 0.44);
  col += rimRed * lidEdge * 0.55 * hiBoost;
  col *= smoothstep(1.2, 0.25, length(uv));
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
