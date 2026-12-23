/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Ribbed glass refraction visual loop with iridescent liquid light.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) { return a + b * cos(6.2831853 * (c * t + d)); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float ribCoord = fract(uv.x * uRibs);
  float lensNormal = sin(ribCoord * 6.2831853);
  float refractOffset = lensNormal * (uRefraction + audioBoost * 0.1);
  float sampleCoord = uv.y + sin(t + uv.x * 2.0) * 0.2 + refractOffset;
  vec3 col = cosinePalette(sampleCoord * uIridescence + t * 0.2, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += vec3(0.1, 0.2, 0.4) * (1.0 - abs(lensNormal));
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
