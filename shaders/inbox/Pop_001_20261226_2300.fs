/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glossy puffed-out heart and star icons glisten with specular highlights and candy-like refraction on a joyful festival backdrop.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  uv *= uScale;
  uv.y += sin(t + uv.x * 2.0) * 0.1;
  float d = length(uv) - 0.4;
  float shape = smoothstep(0.05, 0.0, abs(d));
  float audioBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  vec3 col = vec3(1.0, 0.4, 0.7) * shape * (1.0 + uGlow + audioBoost);
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
