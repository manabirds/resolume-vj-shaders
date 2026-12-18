/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 pal(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  float ribX = fract(uv.x * uRibs) - 0.5;
  float normalX = sin(ribX * 3.14159265);
  float ribEdge = smoothstep(0.46, 0.5, abs(ribX));

  vec2 refrUV = uv + vec2(normalX * uRefraction * (1.0 + audio * 0.8), 0.0);

  float f = sin(refrUV.x * 2.5 + t) * cos(refrUV.y * 3.0 - t * 0.7);
  f += sin(length(refrUV) * 4.0 - t * 1.5) * 0.5;

  float rVal = f * uIridescence;
  vec3 col = pal(rVal);

  col.r += sin(rVal * 2.0 + 0.2) * 0.15;
  col.b += cos(rVal * 2.0 - 0.2) * 0.15;

  col += vec3(ribEdge * 0.35);
  col += vec3(0.9, 0.95, 1.0) * pow(abs(normalX), 8.0) * 0.5;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
