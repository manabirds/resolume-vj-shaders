/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated galvanometer laser beams trace razor-sharp geometric wings with intense white light pooling at sharp vertex turns.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.8
    },
    {
      "NAME": "uDwell",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  uv.x = abs(uv.x);
  vec2 p1 = vec2(0.1, -0.4);
  vec2 p2 = vec2(0.4 * uSpread, 0.2 + tCircle.x * 0.1);
  vec2 p3 = vec2(0.05, 0.5);

  float dwell;
  float d1 = sdSegmentDwell(uv, p1, p2, dwell);
  float d2 = sdSegmentDwell(uv, p2, p3, dwell);
  float d = min(d1, d2);

  float aa = max(fwidth(d), 0.0001);
  float line = smoothstep(0.02 + aa, 0.02 - aa, d);
  float glow = 0.01 / (d + 0.01);

  vec3 col = vec3(0.0, 0.9, 1.0) * (line + glow * uGlow);
  col += vec3(1.0, 1.0, 1.0) * dwell * uDwell;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
