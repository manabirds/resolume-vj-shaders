/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical procedural PCB circuit traces with polar logarithmic spiral interference, inward-outward beat ripples, and traveling data packets.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 0.75 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float pcbHash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.2);
  float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.2);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  vec2 sym = abs(uv) * uScale;
  float r = length(sym);
  float ang = atan(sym.y, sym.x);

  float logR = log(max(r, 0.02));
  float spiralA = 0.5 + 0.5 * sin(ang * 4.0 + logR * 5.5 - t * 2.0 + mid);
  float spiralB = 0.5 + 0.5 * sin(ang * 4.0 - logR * 5.5 + t * 2.0);
  float spiralInterf = spiralA * spiralB;
  float beatRipple = exp(-abs(fract(logR * 1.35 - t * 0.5 - kick * 0.3) - 0.5) * 9.0);

  vec2 grid = sym * uTraceDensity;
  vec2 cid = floor(grid);
  vec2 f = fract(grid) - 0.5;
  float ch = pcbHash21(cid);

  float dTrace = 1.0;
  if (ch < 0.34) {
    dTrace = abs(f.y);
  } else if (ch < 0.68) {
    dTrace = abs(f.x);
  } else {
    float chamfer = abs(abs(f.x) - abs(f.y));
    dTrace = min(chamfer * 0.7071, min(abs(f.x), abs(f.y)) + 0.14);
  }

  float viaRing = abs(length(f) - 0.15);
  float dMin = min(dTrace, viaRing);
  float fw = max(fwidth(dMin), 1e-4);
  float traceMask = smoothstep(0.045 + fw * 1.4, 0.0, dMin) + 0.35 * exp(-dMin * 26.0);

  float packetPos = mod(ch + TIME * uPacketRate + (f.x + f.y) * 0.35, 1.0);
  float packet = pow(smoothstep(0.18, 0.0, abs(packetPos - 0.5)), 2.5);
  float packetBoost = packet * (0.45 + 1.25 * kick + 0.65 * beatRipple);

  vec3 cyanTrace = vec3(0.08, 0.90, 1.00);
  vec3 magentaPulse = vec3(0.92, 0.25, 0.95);
  vec3 hotWhite = vec3(0.95, 0.98, 1.00);

  vec3 baseTint = mix(cyanTrace, magentaPulse, smoothstep(0.25, 0.85, ch));
  vec3 col = baseTint * traceMask * (0.45 + 0.75 * spiralInterf + 0.5 * high);
  col += mix(cyanTrace, hotWhite, packet) * traceMask * packetBoost;
  col += vec3(0.28, 0.75, 1.0) * traceMask * beatRipple * 0.45;
  col *= (0.7 + 0.65 * uGlow);

  float centerMask = uCenterDim > 0.001 ? smoothstep(uCenterDim - 0.025, uCenterDim + 0.085, length(uv)) : 1.0;
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha = mix(1.0, alpha, clamp(uAlphaMode, 0.0, 1.0));
  gl_FragColor = vec4(col, alpha);
}
