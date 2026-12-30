/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Delicate glass optical fibers curl gently outward around an untouched dark circular logo zone, launching rapid glowing sparks along curved stalks that burst briefly at pinpoint tips.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 24.0, "MAX": 64.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float beatBoost = shapeAudio(uAudioLow) * 1.8;
  float sector = 6.2831853 / uFiberCount;

  // Polar angular repetition with curl
  float curlOffset = pow(max(r - uCenterGap, 0.0), 1.6) * uTipCurl;
  float repTheta = mod(theta + curlOffset + sector * 0.5, sector) - sector * 0.5;
  float fiberIdx = floor((theta + curlOffset + sector * 0.5) / sector);
  float seed = fract(sin(fiberIdx * 91.345) * 47453.54);

  // Hairline distance
  float dHair = abs(r * sin(repTheta)) / max(fwidth(r * sin(repTheta)), 1e-4);
  float strand = exp(-dHair * 0.8) * smoothstep(uCenterGap, uCenterGap + 0.04, r);

  // Traveling data spark packets along fibers
  float sparkPhase = fract(TIME * uSpeed * 0.5 + seed * 3.0 + r * uPulseRate);
  float spark = exp(-abs(sparkPhase - 0.5) * 22.0) * (1.0 + beatBoost);

  // Pinpoint sparkling tips
  float tipRadius = 0.75 + seed * 0.2;
  float tipGlint = exp(-abs(r - tipRadius) * 45.0) * exp(-abs(repTheta) * 60.0) * 2.5;

  vec3 colAqua = vec3(0.08, 0.95, 0.75);
  vec3 colCyan = vec3(0.1, 0.65, 1.0);
  vec3 colWhite = vec3(0.95, 0.98, 1.0);

  vec3 col = strand * colCyan * 0.7;
  col += spark * strand * colAqua * 2.2;
  col += tipGlint * colWhite * (1.2 + shapeAudio(uAudioHigh) * 2.0);
  col *= uGlow;

  // Safe gap clear mask
  col *= smoothstep(uCenterGap, uCenterGap + 0.05, r);

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
