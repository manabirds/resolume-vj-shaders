/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Sleek symmetrical Art Deco architectural line art steps inward to frame a pitch-black center logo zone. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float low = shapedFft(audioBass, TIME, 1.0) * uAudioLow;
  vec2 p = abs(uv);
  float steps = floor(max(p.x, p.y) * uStepCount - t * 0.2);
  float lineMask = abs(fract(max(p.x, p.y) * uStepCount - t * 0.2) - 0.5);
  float edge = fwidth(max(p.x, p.y));
  float arch = smoothstep(0.0, 0.04 + edge * 2.0, lineMask);
  float beam = pow(clamp(low, 0.0, 1.0), 2.5) * exp(-abs(p.x - p.y) * 10.0);
  vec3 col = vec3(0.85, 0.9, 1.0) * (1.0 - arch) * uGlow + vec3(1.0, 0.8, 0.4) * beam;
  col = col / (1.0 + col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) * smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r) * uAlphaMode;
  gl_FragColor = vec4(col, alpha);
}
