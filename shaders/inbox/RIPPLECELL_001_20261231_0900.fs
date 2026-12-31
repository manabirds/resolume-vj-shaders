/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Overlapping circular wave sources interfere across a dark plane and snap their squared energy peaks onto an anti-aliased grid of crisp rotated diamond cells surrounded by negative space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float sampleField(vec2 p, float t, float bass) {
  float field = 0.0;
  for (int i = 0; i < 5; i++) {
    float ang = float(i) * 1.256637 + t * 0.4;
    vec2 src = vec2(cos(ang), sin(ang)) * (0.35 + 0.1 * sin(t + float(i)));
    float d = length(p - src) * (18.0 + bass * 8.0);
    field += cos(d - t * 3.0);
  }
  float normF = field * 0.2;
  return normF * normF;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bass = pow(clamp(max(audioBass, 0.0), 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(max(audioHigh, 0.0), 0.0, 1.0), 2.5) * uAudioGain;

  vec2 gridUV = rot45 * (uv * uScale);
  vec2 cellID = floor(gridUV);
  vec2 cellFrac = fract(gridUV) - 0.5;

  vec2 samplePos = (rot45 * (cellID + 0.5)) / uScale;
  samplePos = mix(uv, samplePos, uCellCollapse);

  float sqVal = sampleField(samplePos, tLoop, bass);
  float cellEdge = max(abs(cellFrac.x), abs(cellFrac.y));
  float border = smoothstep(0.48, 0.45, cellEdge);

  vec3 colBase = 0.5 + 0.5 * cos(vec3(0.0, 0.35, 0.7) * 6.283 + sqVal * 2.0 + hueShift * 6.283);
  vec3 fringe = vec3(high * 0.4, 0.0, high * 0.6);
  vec3 col = (colBase + fringe) * sqVal * border * (1.5 + bass * 1.2) * uGlow;

  float r = length(uv);
  col *= smoothstep(0.85, 0.45, r);
  col = acesApprox(col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
