/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Kaleidoscopic Sacred Geometry Tunnel [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float sym = floor(uSymmetry);
  float sector = 6.2831853 / sym;
  a = mod(a, sector) - sector * 0.5;
  a = abs(a);

  vec2 p = vec2(cos(a), sin(a)) * r;
  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float z = mod(tLoop * 0.2 + fi * 0.35, 2.1);
    float scale = 0.15 + fi * 0.18 + z * 0.1;
    vec2 rotP = vec2(p.x * cos(tLoop * 0.1 * fi) - p.y * sin(tLoop * 0.1 * fi),
                     p.x * sin(tLoop * 0.1 * fi) + p.y * cos(tLoop * 0.1 * fi));
    float d = abs(max(abs(rotP.x), abs(rotP.y)) - scale);
    float dHex = abs(dot(abs(rotP), vec2(0.866025, 0.5)) - scale * 0.9);
    float lineDist = min(d, dHex);
    float line = (0.003 / (lineDist + 0.0045)) * uGlow;
    vec3 cNode = vec3(0.1, 0.6, 1.0) * sin(fi * 1.3 + tLoop) + vec3(0.8, 0.2, 0.9) * cos(fi * 0.8);
    col += max(cNode, vec3(0.2)) * line;
  }

  col *= (1.0 + midPulse * 1.8);
  col = rgbHue(col, hueShift);
  col = col / (col + vec3(1.0));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
