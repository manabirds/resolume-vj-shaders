/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Fluted Ribbed Glass Refraction with Liquid Iridescence",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 pal(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float midKick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  float ribCoord = uv.x * uRibs;
  float ribFract = fract(ribCoord) - 0.5;
  float ribLens = ribFract * 2.0;
  float normalX = ribLens * sqrt(max(1.0 - ribLens * ribLens * 0.4, 0.0));
  float refr = normalX * uRefraction * (1.0 + midKick * 0.5);

  vec2 refrUV = uv + vec2(refr, 0.0);
  float wave1 = sin(refrUV.y * 3.5 + t + cos(refrUV.x * 2.0 + t * 0.5));
  float wave2 = cos(refrUV.y * 5.0 - t * 0.8 + sin(refrUV.x * 3.0));
  float field = (wave1 + wave2) * 0.5;

  float spec = pow(max(1.0 - abs(ribFract) * 2.2, 0.0), 12.0);
  vec3 col = vec3(0.0);

  float dR = field * uIridescence + 0.04;
  float dG = field * uIridescence;
  float dB = field * uIridescence - 0.04;
  col.r = pal(dR + t * 0.1).r;
  col.g = pal(dG + t * 0.1 + 0.05).g;
  col.b = pal(dB + t * 0.1 + 0.1).b;

  col += vec3(1.0, 0.95, 0.9) * spec * (0.8 + midKick * 1.5);
  col *= (0.75 + 0.25 * cos(ribFract * 3.14159));

  gl_FragColor = vec4(col, 1.0);
}
