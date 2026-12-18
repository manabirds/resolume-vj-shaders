/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 20.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec4 hexGrid(vec2 p) {
  vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
  return dot(h.xy, h.xy) < dot(h.zw, h.zw) ? vec4(h.xy, hC.xy) : vec4(h.zw, hC.zw + 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audio = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec4 h = hexGrid(p);
  vec2 gv = h.xy;
  vec2 id = h.zw;

  float wave = sin(length(id * 0.4) * 4.0 - t + audio * 2.0) * uWaveHeight;
  float ang = atan(gv.y, gv.x);
  float r = length(gv);

  float faceShade = 0.5;
  if(ang > -0.5236 && ang <= 1.5708) faceShade = 0.85;
  else if(ang > 1.5708 || ang <= -2.618) faceShade = 0.35;
  else faceShade = 0.6;

  float edge = 1.0 - smoothstep(0.42, 0.49, r);
  float borderLine = smoothstep(0.44, 0.49, r);

  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colPink = vec3(1.0, 0.1, 0.6);
  vec3 neon = mix(colCyan, colPink, 0.5 + 0.5 * sin(wave * 3.0 + t + hueShift * 6.28318));

  vec3 col = vec3(faceShade * (0.15 + wave * 0.1));
  col += neon * borderLine * (uGlow * 1.5 + audio);
  col *= edge;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
