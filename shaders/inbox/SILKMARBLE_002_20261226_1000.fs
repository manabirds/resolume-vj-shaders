/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Tensioned satin drapery folds sweep diagonally across the entire frame as two-stage domain warping weaves pearlescent opal marbling and anisotropic specular highlights along taut ridges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float noise(vec2 p) { return sin(p.x * 4.0) * cos(p.y * 4.0); }
float fbm(vec2 p) { float f = 0.0; f += 0.5 * noise(p); f += 0.25 * noise(p * 2.0); return f; }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
  vec2 q = vec2(fbm(p), fbm(p + 1.0));
  vec2 r = vec2(fbm(p + uWarpDepth * q + t), fbm(p + q - t));
  float f = fbm(p + r);
  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + f + length(r) * 0.2));
  float bass = shapedFft(uAudioLow, TIME, 1.0);
  col += vec3(0.3, 0.7, 1.0) * pow(f, 2.0) * uSheen * (1.0 + bass * 1.5);
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
