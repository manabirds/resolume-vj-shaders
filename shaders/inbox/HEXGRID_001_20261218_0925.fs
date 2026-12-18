/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Hexagonal grid energy waves for Layer 3 overlay",
  "CREDIT": "Resolume Expert",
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
  vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
  vec2 id = uv - gv;
  return vec4(gv, id);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float midAudio = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);

  vec4 hc = hexCoords(uv * uScale);
  float d = hexDist(hc.xy);
  float edge = 1.0 - smoothstep(0.48 - uEdgeWidth, 0.48, d);
  float border = smoothstep(0.48 - uEdgeWidth, 0.48, d) * (1.0 - smoothstep(0.48, 0.50, d));

  float radial = sin(length(hc.zw) * 0.8 - t * 3.0);
  float linear = sin(hc.z * 0.6 + hc.w * 0.6 - t * 3.0);
  float wave = mix(radial, linear, uWaveMode);
  wave = smoothstep(0.3, 0.9, wave);

  vec3 cCyan = vec3(0.0, 0.8, 1.0);
  vec3 cMag = vec3(1.0, 0.1, 0.6);
  vec3 cellCol = mix(cCyan, cMag, sin(hc.z * 0.3 + t) * 0.5 + 0.5);

  vec3 col = border * cellCol * 2.5;
  col += edge * cellCol * wave * (0.8 + midAudio * 2.0);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
