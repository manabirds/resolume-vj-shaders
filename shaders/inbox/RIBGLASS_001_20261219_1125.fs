/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Ribbed Glass Flow",
  "DESCRIPTION": "Refracted iridescent liquid light through vertical fluted glass",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosPalette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float midAudio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float ribNormalX = ribCoord * 2.0;
  float ribMask = sqrt(max(0.0, 1.0 - ribNormalX * ribNormalX));

  vec2 refrUV = uv + vec2(ribNormalX * uRefraction * (1.0 + midAudio * 0.4), 0.0);
  float flow = sin(refrUV.y * 3.5 + loopT) + cos(refrUV.x * 2.5 - loopT * 1.5);
  flow += 0.5 * sin((refrUV.x + refrUV.y) * 4.0 + loopT * 2.0);

  float colorPhase = (flow * uIridescence + uv.y * 0.8) * 0.15;
  vec3 colR = cosPalette(colorPhase + 0.02);
  vec3 colG = cosPalette(colorPhase);
  vec3 colB = cosPalette(colorPhase - 0.02);
  vec3 col = vec3(colR.r, colG.g, colB.b);

  float highlight = pow(max(0.0, ribMask), 16.0) * 0.6;
  col += vec3(highlight * (1.0 + midAudio));
  col *= 0.2 + 0.8 * ribMask;

  gl_FragColor = vec4(col, 1.0);
}
