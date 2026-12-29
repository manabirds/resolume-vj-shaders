/*{ "ISFVSN": "2.0", "CATEGORIES": [ "CHEVRON" ], "CREDIT": "Expert VJ", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical V-Shape Chevron Laser Frame LED Overlay with Center Logo Safe Zone", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.4 * uDirection, 8.0) / 8.0 * 6.28318;
  vec3 col = vec3(0.0);
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float r = length(uv);
  if (r > uCenterGap) {
    vec2 suv = vec2(abs(uv.x), uv.y);
    float d = abs(suv.y - suv.x * uSlope - t);
    float pattern = mod(d, uSpacing);
    float intensity = (uGlow + audioLow * 0.01) / (pattern + 0.005);
    col += vec3(0.1, 0.7, 1.0) * intensity;
  }
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
