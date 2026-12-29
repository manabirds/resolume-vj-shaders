/*{
  "DESCRIPTION": "OPART v3 - Kinetic optical-art warped checkerboard wave field with chromatic rim highlights",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["OPART", "Optical", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.48, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float warp = 0.26 * sin(r * 7.5 - t * 2.1);
  vec2 p = vec2(uv.x + warp * cos(a * 2.0), uv.y + warp * sin(a * 2.0)) * uScale;
  float wave = sin(p.x * 3.14159) * sin(p.y * 3.14159);
  float checker = smoothstep(-0.18, 0.18, wave);
  float contour = exp(-abs(wave) * 10.0);

  vec3 col = mix(pal(0.58 + r * 0.3 - t * 0.06) * 0.16, pal(0.08 + r * 0.35 + t * 0.08), checker)
           + pal(0.75 + a * 0.16) * contour * 0.55;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
