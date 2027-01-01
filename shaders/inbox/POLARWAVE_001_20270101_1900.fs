/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric rings of pure green and blue oscilloscope wave frequencies pulse and ripple around a completely dark, wide-open center zone reserved for brand logos.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  if (r > uCenterGap) {
    float lowBoost = shapeAudio(uAudioLow);
    float midBoost = shapeAudio(uAudioMid);
    float highBoost = shapeAudio(uAudioHigh);
    for (int i = 0; i < 6; i++) {
      float fi = float(i);
      float ringR = 0.45 + fi * 0.08;
      float amp = uWaveAmp * (1.0 + (fi < 2.0 ? lowBoost : (fi < 4.0 ? midBoost * 1.5 : highBoost * 2.0)));
      float wave = ringR + amp * sin(uHarmonic * theta + t * (1.0 + fi * 0.2));
      float d = abs(r - wave);
      float intensity = 0.005 / (d + 0.002);
      vec3 ringCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.4, 0.2, 0.9), fi / 5.0);
      col += ringCol * intensity * uGlow;
    }
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
