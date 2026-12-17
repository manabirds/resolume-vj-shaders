/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing Truchet Tile Dual-Arc Circuits for Layer 3 LED Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float truchetLayer(vec2 st, float tLoop, float audioBoost, float lineW) {
  vec2 cellId = floor(st);
  vec2 gv = fract(st) - 0.5;
  float rnd = hash21(cellId);
  if (rnd > 0.5) gv.x = -gv.x;

  vec2 arcCenter1 = gv - vec2(0.5, 0.5);
  vec2 arcCenter2 = gv - vec2(-0.5, -0.5);
  float d1 = abs(length(arcCenter1) - 0.5);
  float d2 = abs(length(arcCenter2) - 0.5);
  float d = min(d1, d2);

  float a1 = atan(arcCenter1.y, arcCenter1.x);
  float a2 = atan(arcCenter2.y, arcCenter2.x);
  float pulse1 = sin(a1 * 4.0 - tLoop * 3.0 + rnd * 6.2831853);
  float pulse2 = sin(a2 * 4.0 - tLoop * 3.0 + (1.0 - rnd) * 6.2831853);
  float pulse = (d1 < d2) ? pulse1 : pulse2;
  pulse = pow(clamp(pulse * 0.5 + 0.5, 0.0, 1.0), 3.0) * (1.0 + audioBoost * 2.0);

  float wire = smoothstep(lineW, 0.0, d);
  float glow = exp(-d * 20.0 / max(lineW, 0.01)) * 0.6;
  return (wire * 1.2 + glow) * (0.4 + 1.2 * pulse);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  float audioBoost = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float l1 = truchetLayer(uv * uScale, tLoop, audioBoost, uLineWidth);
  float l2 = truchetLayer(uv * (uScale * 0.5) + vec2(0.5), tLoop * 0.7, audioBoost, uLineWidth * 1.4);
  float circuit = mix(l1, max(l1, l2), uMultiScale);

  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colPurple = vec3(0.8, 0.2, 1.0);
  vec3 col = mix(colCyan, colPurple, 0.5 + 0.5 * sin(length(uv) * 4.0 - tLoop)) * circuit;

  if (hueShift > 0.001) {
    float a = hueShift * 6.2831853;
    mat2 rot = mat2(cos(a), -sin(a), sin(a), cos(a));
    col.gb = rot * col.gb;
    col = abs(col);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
