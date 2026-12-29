/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An elegant horizontal bundle of ultra-thin platinum-white and sapphire silk threads flows smoothly across the pitch-black screen.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioP = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  const int NUM_THREADS = 16;
  for (int i = 0; i < NUM_THREADS; i++) {
    float fi = float(i);
    float yOffset = (fi - 7.5) * 0.05;
    float wave = sin(uv.x * uTwist + t + fi * uPhaseSpread) * uWaveAmp * (1.0 + audioP);
    float d = abs(uv.y - (yOffset + wave));
    float intensity = 0.002 / (d + 0.001);
    vec3 threadCol = mix(vec3(0.8, 0.9, 1.0), vec3(0.1, 0.4, 0.9), fi / 15.0);
    col += threadCol * intensity * uGlow;
  }
  
  col *= smoothstep(1.5, 1.2, abs(uv.x));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col = (1.0 - exp(-col * 1.3));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
