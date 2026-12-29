/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A luminous symmetrical Gielis superformula shape smoothly morphs its geometric petal count while radiating delicate glowing outlines.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float a = 1.0, b = 1.0;
  float m = uLobes;
  float n1 = 0.3, n2 = 0.3, n3 = 0.3;
  float phi = m * theta / 4.0;
  float rad = pow(pow(abs(cos(phi)/a), n2) + pow(abs(sin(phi)/b), n3), -1.0/n1);
  
  float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  rad *= (1.0 + audioP * 0.3);
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 10; i++) {
    if (float(i) >= uLayers) break;
    float fi = float(i);
    float layerRad = rad * (0.4 + fi * 0.15);
    float d = abs(r - layerRad);
    float line = 0.003 / (d + 0.001);
    vec3 tint = 0.5 + 0.5 * cos(6.2831853 * (fi * 0.15 + vec3(0.0, 0.33, 0.67)));
    col += tint * line * uGlow;
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col = (1.0 - exp(-col * 1.3));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
