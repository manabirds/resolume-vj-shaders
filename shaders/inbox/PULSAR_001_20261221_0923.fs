/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Pulsar shockwave rings and symmetrical beam core [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 acesTonemap(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float tCycle = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float wave = sin(r * uRingFreq - tCycle * 3.0);
  float ring = pow(max(wave, 0.0), 8.0) * exp(-r * 2.2);

  float rot = tCycle * 0.5;
  float beamPattern = abs(cos((theta - rot) * uBeamCount * 2.0));
  float beams = pow(beamPattern, uBeamTightness) * exp(-r * 1.5);

  float core = (0.018 / (r + 0.015)) * (1.0 + kick * 2.2);
  vec3 ringCol = vec3(0.0, 0.85, 1.0) * ring * (1.2 + kick * 1.5);
  vec3 beamCol = vec3(0.3, 0.7, 1.0) * beams * 1.5;
  vec3 coreCol = vec3(1.0, 1.0, 1.0) * core + vec3(0.1, 0.8, 1.0) * core * 0.8;

  vec3 col = ringCol + beamCol + coreCol;
  col = rgbHue(col, hueShift);
  col = acesTonemap(col);

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
