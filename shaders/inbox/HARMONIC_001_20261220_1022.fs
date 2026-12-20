/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing waves for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265;
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec3 col = vec3(0.0);
  for (int i = 0; i < 16; i++) {
    if (float(i) < uStrings) {
      float fi = float(i);
      float norm = fi / max(1.0, uStrings - 1.0);
      float mode = floor(uHarmonics) + fi;
      float omega = t * (1.0 + fi * 0.15);
      float audioWeight = (fi < 5.0) ? pow(clamp(uAudioLow, 0.0, 1.0), 2.5) : ((fi < 11.0) ? pow(clamp(uAudioMid, 0.0, 1.0), 2.5) : pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));
      float yPos = (norm - 0.5) * 0.8 + uAmplitude * (1.0 + 2.0 * audioWeight) * sin(PI * mode * (uv.x + 0.5)) * sin(omega);
      float dist = abs(uv.y - yPos);
      float intensity = 0.0015 / (dist * dist + 0.0003);
      vec3 stringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.1, 1.0), norm);
      if (fi == 0.0 || fi == uStrings - 1.0) stringCol = vec3(1.0);
      col += stringCol * intensity * (0.5 + 1.5 * audioWeight);
    }
  }
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
