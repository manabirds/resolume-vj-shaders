/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float ringWave = sin(r * uRingFreq - t * 4.0);
  float rings = pow(max(ringWave, 0.0), 8.0) * exp(-r * 2.8);
  rings *= (1.0 + kick * 2.0);

  float rot = t * 0.5;
  float beamCount = floor(uBeamCount + 0.5) * 2.0;
  float beamPattern = pow(abs(cos((theta - rot) * beamCount)), uBeamTightness);
  beamPattern *= exp(-r * 3.2);

  float core = 0.035 / (r + 0.015);
  core = pow(core, 1.3) * (1.0 + kick * 2.5);

  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colIce = vec3(0.4, 0.7, 1.0);
  vec3 colWhite = vec3(1.0, 1.0, 1.0);

  vec3 col = rings * colCyan * 1.6 + beamPattern * colIce * 2.0 + core * colWhite * 0.9;
  col *= glowIntensity;

  if (hueShift > 0.001) {
    col = hsv2rgb(col + vec3(hueShift, 0.0, 0.0));
  }

  col = col / (col + vec3(0.8));
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
