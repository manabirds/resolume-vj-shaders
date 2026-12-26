/*{ "ISFVSN": "2.0", "DESCRIPTION": "Complex Chladni 2D standing-wave resonance filaments form intricate nodal dust lines across a square boundary, shifting modes rhythmically to electronic beats. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float aSub = pow(clamp(audioBass + uAudioSub, 0.0, 1.0), 2.5);
  float n = uModeN + floor(sin(t) * 2.0);
  float m = uModeM + floor(cos(t) * 2.0);
  float f = 1.0 * sin(n * 3.14159265 * uv.x) * sin(m * 3.14159265 * uv.y) + 1.0 * sin(m * 3.14159265 * uv.x) * sin(n * 3.14159265 * uv.y);
  vec2 grad = vec2(
    n * 3.14159265 * cos(n * 3.14159265 * uv.x) * sin(m * 3.14159265 * uv.y),
    m * 3.14159265 * sin(n * 3.14159265 * uv.x) * cos(m * 3.14159265 * uv.y)
  );
  float d = abs(f) / max(length(grad), 0.0001);
  float filament = smoothstep(uLineWidth, 0.0, d);
  vec3 col = vec3(0.0);
  if (abs(uv.x) < 0.7 && abs(uv.y) < 0.7) {
    vec3 c = 0.5 + 0.5 * cos(6.2831853 * (f * 0.2 + vec3(0.0, 0.25, 0.5) + t * 0.1));
    col = c * filament * (1.0 + aSub * 2.0);
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col * alpha, alpha);
}
