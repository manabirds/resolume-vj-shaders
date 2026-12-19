/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Geometric mandala shockwave bursts synchronized to audio kicks on pure black background.",
  "CREDIT": "VJ Local Generator (SHOCKRING)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SHOCKRING", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

vec3 acesFilm(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float rad = fract(fi / 6.0 + t * 0.45) * 0.85;
    float petal = cos(a * floor(uPetals + 0.5) + t * (1.5 - fi * 0.2)) * 0.055 * (1.0 + bass * 0.9);
    float ring = exp(-abs(r - (rad + petal)) * 55.0) * sin(rad / 0.85 * 3.14159);
    vec3 c = 0.55 + 0.45 * cos(6.28318 * (fi * 0.16 + t * 0.2 + vec3(0.0, 0.33, 0.67)));
    col += c * ring * (1.2 + bass * 1.8);
  }
  col = acesFilm(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
