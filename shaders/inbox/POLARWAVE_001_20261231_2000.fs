/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings orbit a clean center logo safe zone while reacting dynamically to sound frequencies.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  if (r > uCenterGap) {
    for (int i = 0; i < 6; i++) {
      float fi = float(i);
      float baseRadius = uCenterGap + 0.08 + fi * 0.06;
      float bandAudio = (i < 2) ? bass : ((i < 4) ? mid : high);
      float wave = sin(theta * uHarmonic + t * (fi + 1.0)) * (uWaveAmp + bandAudio * 0.1);
      float ringDist = abs(r - (baseRadius + wave));
      float intensity = 0.002 / (ringDist + 0.002);
      vec3 ringColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), fi / 5.0);
      col += ringColor * intensity * uGlow;
    }
  }
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
