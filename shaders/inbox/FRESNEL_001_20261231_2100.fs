/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Stepped lighthouse Fresnel lens rings project sharp sawtooth annular refraction bands around an isolated logo safe zone. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  float t = mod(TIME * uSweepSpeed, 8.0) * 0.785398;
  float bass = shapedFft(audioBass, TIME, 1.0);
  float med = shapedFft(audioMed, TIME, 1.5);
  float high = shapedFft(audioHigh, TIME, 2.0);
  float angle = atan(uv.y, uv.x) + t + med * 0.5;
  float ringVal = fract((r - bass * 0.05) * uRingDensity - t * 0.2);
  float sawtooth = abs(ringVal - 0.5) * 2.0;
  float beam = pow(0.5 + 0.5 * cos(angle * 4.0 - t), 3.0);
  float edge = fwidth(r);
  float spec = smoothstep(0.0, 0.05 + edge * 2.0, 1.0 - sawtooth);
  vec3 col = vec3(0.2, 0.7, 1.0) * spec * (1.0 + beam * 1.5);
  col += vec3(0.9, 0.3, 0.8) * spec * high * uDispersion;
  col = col / (1.0 + col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) * smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
  gl_FragColor = vec4(col, alpha);
}
