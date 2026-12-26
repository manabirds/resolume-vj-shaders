/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A cascade of razor-sharp concentric diamond wireframe frames converges inward, creating bright additive intersection flares while preserving a spacious pitch-black center logo safe zone. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * uDirection, 8.0) / 8.0;
  float bass = shapeAudio(audioBass + uAudioLow);
  float rVal = abs(uv.x) + abs(uv.y) * uAspectSkew;
  if (rVal < uCenterGap) {
    gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0);
    return;
  }
  float d = fract(rVal * uScale - t * 4.0);
  float lineW = 0.03 + 0.02 * bass;
  float edge = smoothstep(lineW, 0.0, abs(d - 0.5));
  float flare = pow(clamp(1.0 - abs(uv.x) - abs(uv.y), 0.0, 1.0), 4.0) * uFlareGain * (1.0 + 2.0 * bass);
  vec3 col = vec3(0.1, 0.9, 1.0) * edge * uGlow + vec3(0.9, 0.2, 0.8) * flare;
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
