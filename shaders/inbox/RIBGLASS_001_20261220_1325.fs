/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Iridescent Ribbed Glass Columns",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float boost = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 0.3;

  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float lensNorm = ribCoord * 2.0;
  float lensRefract = sign(lensNorm) * pow(abs(lensNorm), 1.5) * (uRefraction + boost);

  vec2 warpedUV = uv + vec2(lensRefract, 0.0);
  float flow = sin(warpedUV.y * 3.0 + cos(warpedUV.x * 2.5 + t) + t * 0.5);
  flow += 0.5 * cos(warpedUV.x * 4.0 - t * 0.8);

  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  vec3 col = cosPalette(flow * uIridescence + lensNorm * 0.2, a, b, c, d);

  float ribEdge = 1.0 - smoothstep(0.42, 0.5, abs(ribCoord));
  float ribSpec = pow(abs(lensNorm), 4.0) * 0.45;
  col = col * ribEdge + vec3(ribSpec);
  gl_FragColor = vec4(col, 1.0);
}
