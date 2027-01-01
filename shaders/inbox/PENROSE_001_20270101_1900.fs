/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A non-repeating 5-fold mosaic of obsidian tiles bound by glowing champagne-gold ridges shifts its internal geometry without ever breaking its crystalline symmetry.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float penroseWaves(vec2 p, float t, out float ridgeMin) { float s = 0.0; ridgeMin = 10.0; for (int i = 0; i < 5; i++) { float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25); float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6 * (mod(float(i), 2.0) * 2.0 - 1.0)); s += w; ridgeMin = min(ridgeMin, abs(w)); } return s; }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 p = uv * (uScale + shapedFft(audioBass, TIME, 0.5) * 1.5 * uAudioGain);
  float ridgeMin;
  float wSum = penroseWaves(p, t, ridgeMin);
  float seam = smoothstep(0.12, 0.0, ridgeMin);
  vec3 col = vec3(0.02, 0.03, 0.07);
  vec3 cyan = vec3(0.02, 0.71, 0.83);
  vec3 indigo = vec3(0.31, 0.27, 0.90);
  vec3 gold = vec3(0.96, 0.77, 0.41);
  vec3 ridgeCol = mix(cyan, indigo, 0.5 + 0.5 * sin(wSum + t));
  ridgeCol = mix(ridgeCol, gold, uGoldMix);
  col += ridgeCol * seam * (uGlow + audioMed * uAudioGain);
  col += gold * (1.0 - smoothstep(0.0, 0.4, length(uv))) * 0.15;
  gl_FragColor = vec4(acesApprox(col), 1.0);
}
