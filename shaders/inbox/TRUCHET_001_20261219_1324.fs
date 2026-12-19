/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Truchet Tile Dual-Arc Circuit Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

vec3 renderTruchet(vec2 uv, float scale, float loopTau, float lowPulse) {
  vec2 st = uv * scale;
  vec2 id = floor(st);
  vec2 gv = fract(st) - 0.5;

  float rnd = hash21(id);
  if (rnd > 0.5) gv.x = -gv.x;

  // Dual diagonal arcs
  vec2 c1 = gv - vec2(-0.5, -0.5);
  vec2 c2 = gv - vec2(0.5, 0.5);
  float d1 = abs(length(c1) - 0.5);
  float d2 = abs(length(c2) - 0.5);
  float d = min(d1, d2);

  // Line rendering
  float line = smoothstep(uLineWidth, 0.0, d);

  // Traveling light pulse along arc angle
  float ang = (d1 < d2) ? atan(c1.y, c1.x) : atan(c2.y, c2.x);
  float pulse = pow(0.5 + 0.5 * sin(ang * 4.0 + rnd * 6.28 - loopTau * 2.0), 8.0);
  
  vec3 baseCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), rnd);
  return (baseCol * line * 0.4 + vec3(1.0, 1.0, 1.0) * line * pulse * 2.2) * (1.0 + lowPulse * 1.2);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float lowPulse = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec3 col = renderTruchet(uv, uScale, loopTau, lowPulse);
  if (uMultiScale > 0.05) {
    col += renderTruchet(uv + 0.25, uScale * 2.0, loopTau * 1.5, lowPulse) * uMultiScale * 0.6;
  }

  // Black-floor clipping
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
