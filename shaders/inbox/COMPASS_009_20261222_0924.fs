/*{ "ISFVSN": "2.0", "CREDIT": "VJ Shader", "CATEGORIES": [ "Compass" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  uv *= uScale;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float ring = abs(r - 0.5);
  float ticks = abs(sin(a * uTicks));
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float pat = smoothstep(0.02, 0.0, ring) * (ticks + 0.2);
  vec3 col = vec3(1.0, 0.8, 0.2) * pat * (1.0 + mid * 2.0);
  col += vec3(0.0, 0.7, 1.0) * smoothstep(0.01, 0.0, abs(r - 0.3));
  col = max(col - 0.05, 0.0);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
