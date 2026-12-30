/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Iridescent liquid light gradients glide behind parallel cylindrical glass ribs that bend every spectral band into rhythmic optical repetitions across the full frame.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midAudio = shapeAudio(uAudioMid);

  float ribX = uv.x * uRibs;
  float ribGv = fract(ribX) - 0.5;
  float ribNormal = ribGv * 2.0;
  float lensBend = ribNormal * sqrt(max(0.0, 1.0 - ribNormal * ribNormal * 0.8));

  vec2 refrUV = uv + vec2(lensBend * uRefraction, 0.0);
  float wave = sin(refrUV.x * 2.5 + loopT) * 0.4 + cos(refrUV.y * 3.2 - loopT * 0.7) * 0.35;
  wave += sin(length(refrUV) * 4.0 + loopT * 1.2) * 0.25;

  float specShift = lensBend * 0.12 * uIridescence;
  vec3 col = vec3(0.0);
  col.r = palette(wave + specShift + hueShift).r;
  col.g = palette(wave + hueShift).g;
  col.b = palette(wave - specShift + hueShift).b;

  float ribEdge = smoothstep(0.48, 0.42, abs(ribGv));
  float ribHighlight = pow(max(0.0, 1.0 - abs(ribNormal - 0.35)), 12.0) * (1.0 + midAudio * 1.5);
  col = col * ribEdge + vec3(ribHighlight * 0.65);

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
