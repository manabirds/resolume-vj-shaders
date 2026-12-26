/*{ "ISFVSN": "2.0", "DESCRIPTION": "Circular polariscope isochromatic stress fringe rings frame the outer viewport in vibrant rainbow gradients while maintaining a pitch-black protected center. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapedFft(audioBass, TIME, 0.5);
  float med = shapedFft(audioMed, TIME, 1.0);
  float high = shapedFft(audioHigh, TIME, 2.0);
  vec2 p1 = vec2(0.55 * cos(t), 0.55 * sin(t));
  vec2 p2 = vec2(0.55 * cos(t + 1.5707), 0.55 * sin(t + 1.5707));
  vec2 p3 = vec2(0.55 * cos(t + 3.1415), 0.55 * sin(t + 3.1415));
  vec2 p4 = vec2(0.55 * cos(t + 4.7123), 0.55 * sin(t + 4.7123));
  float d1 = length(uv - p1);
  float d2 = length(uv - p2);
  float d3 = length(uv - p3);
  float d4 = length(uv - p4);
  float stress = 0.1 / max(d1, 0.02) + 0.1 / max(d2, 0.02) + 0.1 / max(d3, 0.02) + 0.1 / max(d4, 0.02);
  stress *= (1.0 + 0.5 * bass);
  float fringeOrder = stress * uFringeFreq + med * 4.0;
  vec3 col = vec3(0.0);
  if (r > uCenterGap) {
    vec3 fringeColor = 0.5 + 0.5 * cos(6.2831853 * (fringeOrder * 0.15 + vec3(0.0, 0.15, 0.3) + high * 0.2));
    float mask = smoothstep(uCenterGap, uCenterGap + 0.08, r);
    col = fringeColor * stress * uGlow * mask;
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, luma);
  gl_FragColor = vec4(col * alpha, alpha);
}
