/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Undulating northern lights curtains ripple vertically across the full viewport through anisotropic fractional brownian motion. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float noise(vec2 p) { return sin(p.x * 4.0) * cos(p.y * 4.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float mid = shapedFft(audioMed, TIME, 1.5) * uAudioMid;
  vec2 st = vec2(uv.x * uScale, uv.y * 0.2 + t);
  float n = noise(st) + 0.5 * noise(st * 2.0 - t);
  float curtain = smoothstep(uHeight, uHeight + 0.4, uv.y + n * 0.15 + mid * 0.1);
  vec3 col = mix(vec3(0.05, 0.4, 0.3), vec3(0.1, 0.8, 0.6), curtain);
  col += vec3(0.3, 0.1, 0.6) * exp(-abs(uv.y - uHeight) * 5.0) * uIntensity;
  gl_FragColor = vec4(acesApprox(col), 1.0);
}
