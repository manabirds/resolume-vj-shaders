/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing Hex Grid Energy Waves (Layer 3 Overlay)",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec4 hexCoords(vec2 uv) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(uv, r) - h;
  vec2 b = mod(uv - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = uv - gv;
  return vec4(gv, id);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));

  vec4 hex = hexCoords(uv * uScale);
  vec2 p = abs(hex.xy);
  float hexDist = max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
  float borderDist = abs(0.5 - hexDist);
  float borderGlow = smoothstep(uEdgeWidth, 0.0, borderDist);

  float radialWave = sin(length(hex.zw) * 0.8 - t * 2.0);
  float diagWave = sin((hex.z + hex.w) * 0.6 - t * 2.0);
  float wave = mix(radialWave, diagWave, uWaveMode);
  wave = pow(max(0.0, wave), 4.0);

  float midPulse = pow(clamp(uAudioMid > 0.0 ? uAudioMid : audioMed, 0.0, 1.0), 2.5);
  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colMagenta = vec3(1.0, 0.05, 0.7);
  vec3 col = mix(colCyan, colMagenta, 0.5 + 0.5 * tCirc.x) * (borderGlow * (1.0 + wave * 3.5));
  col += borderGlow * 0.8 * midPulse;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
