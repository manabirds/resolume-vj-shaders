/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-Arc Truchet Tile Circuit [Layer3 / Blend: Add or Screen]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

vec3 truchetLayer(vec2 uv, float scale, float t, float kick) {
  vec2 p = uv * scale;
  vec2 id = floor(p);
  vec2 gv = fract(p);
  float rnd = hash21(id);
  if (rnd > 0.5) gv.x = 1.0 - gv.x;

  float d1 = length(gv) - 0.5;
  float d2 = length(gv - 1.0) - 0.5;
  float arcD = min(abs(d1), abs(d2));

  float ang = (d1 < d2) ? atan(gv.y, gv.x) : atan(gv.y - 1.0, gv.x - 1.0);
  float pulse = sin(ang * 4.0 + (rnd > 0.5 ? t : -t) * 3.0) * 0.5 + 0.5;
  pulse = pow(pulse, 4.0) * (1.2 + kick * 2.0);

  float fw = max(fwidth(arcD), 0.002);
  float lineA = smoothstep(fw + uLineWidth * 0.15, 0.0, arcD);
  vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), pulse * 0.5) * lineA;
  col += vec3(0.7, 0.9, 1.0) * pulse * lineA * 1.2;
  return col;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = shapeAudio(uAudioLow);

  vec3 col = truchetLayer(uv, uScale, t, kick);
  if (uMultiScale > 0.05) {
    vec3 col2 = truchetLayer(uv + vec2(0.5), uScale * 2.0, t * 1.3, kick);
    col = mix(col, col + col2 * 0.8, uMultiScale);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
