/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Heavy metallic industrial plates and multi-layered gears rotate around an intense glowing sci-fi energy core. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float bass = shapedFft(audioBass, TIME, 1.0) * uAudioGain;
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float core = smoothstep(0.4 + bass * 0.1, 0.0, r);
  float gear = sin(ang * 12.0 + t * 2.0) * 0.5 + 0.5;
  vec3 col = vec3(0.1, 0.6, 1.0) * core * uGlow + vec3(0.9, 0.3, 0.8) * gear * smoothstep(0.6, 0.2, r);
  gl_FragColor = vec4(acesApprox(col), 1.0);
}
