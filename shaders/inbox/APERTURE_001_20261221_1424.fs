/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical iris shutter blades with safe central zone and tick gauge.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.9 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 48.0, "MIN": 12.0, "MAX": 96.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  float kick = shapeAudio(uAudioLow) * 0.25;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  float r = length(uv);
  float th = atan(uv.y, uv.x) + t * 0.2;

  float n = floor(uBlades + 0.5);
  float sector = 6.2831853 / n;
  float fth = mod(th, sector) - 0.5 * sector;
  vec2 p = vec2(cos(fth), sin(fth)) * r;

  float openR = max(uOpenAmount, 0.35) + kick;
  vec2 bDir = vec2(cos(openR * 1.5), sin(openR * 1.5));
  float bladeEdge = dot(p, bDir) - openR * 0.7;
  float bladeAA = abs(bladeEdge) / max(fwidth(bladeEdge), 1e-4);
  float bladeLine = clamp(1.0 - bladeAA * 0.5, 0.0, 1.0);
  float bladeGlow = 0.002 * uGlow / max(bladeEdge * bladeEdge + 0.0003, 1e-5);

  float tickTh = atan(uv.y, uv.x);
  float tickCount = floor(uTickDensity + 0.5);
  float tickPhase = fract(tickTh * tickCount / 6.2831853);
  float tickLine = smoothstep(0.4, 0.5, abs(tickPhase - 0.5));
  float tickRing = smoothstep(0.006, 0.0, abs(r - 0.48));
  float gauge = tickLine * tickRing;

  float outerRing = smoothstep(0.004, 0.0, abs(r - 0.5));

  vec3 col = vec3(0.1, 0.6, 1.0) * (bladeLine + bladeGlow);
  col += vec3(0.7, 0.85, 1.0) * outerRing * 1.2;
  col += vec3(0.3, 0.8, 1.0) * gauge * 1.5;

  col *= smoothstep(openR * 0.85, openR * 0.95, r);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
