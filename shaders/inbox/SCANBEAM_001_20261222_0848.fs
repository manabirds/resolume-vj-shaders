/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-Sharp Sweeping Laser Scan Beams",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "beamColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesFilm(vec3 x) {
  float a = 2.51, b = 0.03, c = 2.43, d = 0.59, e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  float audioBoost = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 1.5;

  vec3 col = vec3(0.0);

  for (int i = 0; i < 16; i++) {
    if (float(i) >= uBeamCount) break;
    float fi = float(i);
    float angle = sin(t * 0.8 + fi * 0.5) * uSpread;
    mat2 rMat = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 rotUV = rMat * uv;

    float beamCenter = sin(t * 1.5 + fi * 0.8) * 0.35;
    float dist = abs(rotUV.x - beamCenter);

    float core = exp(-dist * uSharpness * 4.0) * (1.2 + audioBoost);
    float halo = 0.003 / (dist + 0.02);
    vec3 c = mix(beamColor.rgb, vec3(0.8, 0.2, 1.0), fi / 16.0);

    col += (c * core * 2.0 + c * halo);
  }

  col = acesFilm(col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
