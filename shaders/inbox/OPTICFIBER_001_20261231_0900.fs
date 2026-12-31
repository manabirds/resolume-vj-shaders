/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Delicate curving optical fiber strands fan radially outward from a guaranteed pitch-black central circle, flashing pinpoint sparks at their fluttering outer tips as luminous pulses stream away from the void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 24.0, "MAX": 64.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float th = atan(uv.y, uv.x);

  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bLow = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float bHigh = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

  float strands = floor(uFiberCount);
  float angleStep = 6.2831853 / strands;
  float seg = floor((th + 3.14159265) / angleStep);
  float segAngle = (seg + 0.5) * angleStep - 3.14159265;
  float localTh = th - segAngle;

  float randSeed = fract(sin(seg * 127.1) * 43758.5453);
  float curl = sin(r * 8.0 + tLoop * 2.0 + randSeed * 6.28) * uTipCurl * (r - uCenterGap);
  float dFiber = abs(localTh * r - curl);

  float mask = smoothstep(uCenterGap, uCenterGap + 0.04, r);
  float fiberLine = 0.0015 / max(dFiber, 0.0004);
  fiberLine = clamp(fiberLine, 0.0, 2.5);

  float pulse = sin((r * 12.0 - tLoop * uPulseRate * 5.0) + randSeed * 6.28) * 0.5 + 0.5;
  pulse = pow(pulse, 6.0) * (1.2 + bLow * 2.0);

  float tipR = 0.65 + randSeed * 0.15;
  float tipSpark = exp(-abs(r - tipR) * 60.0) * exp(-abs(localTh * r) * 70.0);
  tipSpark *= (1.5 + bHigh * 3.5) * (0.6 + 0.4 * sin(tLoop * 8.0 + randSeed * 10.0));

  vec3 strandCol = 0.5 + 0.5 * cos(vec3(0.0, 0.3, 0.6) * 6.283 + randSeed * 2.0 + hueShift * 6.283);
  vec3 col = (strandCol * fiberLine * (0.6 + pulse) + vec3(0.85, 1.0, 1.0) * tipSpark * 2.5) * mask * uGlow;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
