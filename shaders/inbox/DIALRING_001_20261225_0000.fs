/*{ "ISFVSN": "2.0", "CATEGORIES": [ "DIALRING" ], "CREDIT": "Expert VJ", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric HUD Chronograph Dial Overlay with Center Logo Safe Zone", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.3, 8.0) / 8.0 * 6.28318;
  float r = length(uv) * uScale;
  float theta = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  if (r > uCenterGap) {
    for(int i=0; i<8; i++) {
      if(float(i) >= uRingCount) continue;
      float ringR = 0.4 + float(i) * 0.12;
      float d = abs(r - ringR);
      float tick = step(0.9, cos(theta * uTickDensity + t * uDirection * float(i+1)));
      float intensity = (uGlow + audioHigh * 0.005) / (d + 0.002);
      col += vec3(0.2, 0.6, 1.0) * intensity * (tick + 0.5);
    }
  }
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
