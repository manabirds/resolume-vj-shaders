/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Topographic Elevation Contour Lines",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float getHeight(vec2 p, vec2 tCircle) {
  float h = sin(p.x * 2.0 + tCircle.x) * cos(p.y * 2.0 + tCircle.y);
  h += 0.5 * sin(p.x * 4.5 - tCircle.y) * cos(p.y * 4.0 + tCircle.x);
  h += 0.25 * sin(p.x * 9.0 + p.y * 8.0);
  return h * 0.5 + 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(uv.x, uv.y / max(1.0 - uv.y * uTilt, 0.2)) * uScale;

  float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));

  float h = getHeight(p, tCircle);
  float scaledH = h * uLevels;

  float lineDist = abs(fract(scaledH) - 0.5);
  float grad = max(fwidth(scaledH), 0.0001);
  float contour = smoothstep(grad * 1.5, 0.0, lineDist);

  float audioPulse = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 1.5;
  float glow = exp(-lineDist / max(grad * 3.0, 0.001)) * 0.4 * (1.0 + audioPulse);

  vec3 lowCol = hsv2rgb(vec3(fract(0.55 + hueShift), 0.8, 1.0));
  vec3 highCol = hsv2rgb(vec3(fract(0.12 + hueShift), 0.9, 1.0));
  vec3 col = mix(lowCol, highCol, h) * (contour + glow);

  col *= smoothstep(1.8, 0.8, length(uv));
  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
