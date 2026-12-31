/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An elegant horizontal bundle of razor-thin parallel platinum-white and sapphire silk filament threads flows smoothly across the frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.6 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  for (int i = 0; i < 16; i++) {
    float fi = float(i) - 7.5;
    float yOffset = fi * 0.03 + sin(uv.x * uTwist + t + fi * 0.2) * uWaveAmp * (1.0 + bass * 0.5);
    float dist = abs(uv.y - yOffset);
    float intensity = 0.0015 / (dist * dist * 80.0 + 0.005);
    vec3 threadColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.95, 1.0), fract(fi * 0.15 + 0.5));
    col += threadColor * intensity * uGlow * (1.0 + mid);
  }
  col *= smoothstep(0.8, 0.65, abs(uv.x));
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
