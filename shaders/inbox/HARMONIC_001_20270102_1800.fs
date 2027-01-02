/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Harmonic standing-wave strings vibrate across pure pitch-black emptiness, sculpted by multi-band audio energy. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float strCount = floor(uStrings);
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= strCount) break;
    float yOffset = (float(i) / (strCount - 1.0) - 0.5) * 0.8;
    float wave = sin(uv.x * 3.14159265 * uHarmonics + t * (float(i) + 1.0)) * uAmplitude;
    float dist = abs(uv.y - (yOffset + wave));
    float line = smoothstep(0.008, 0.0, dist);
    col += vec3(0.1, 0.7, 1.0) * line;
  }
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
