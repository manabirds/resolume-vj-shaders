/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Iridescent liquid light gradients refracted through vertical fluted ribbed glass pillars.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + t));
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float aspect = RENDERSIZE.x / RENDERSIZE.y;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float midReact = shapeAudio(uAudioMid) * 1.5 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;

  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float lensNorm = ribCoord * 2.0;
  float refrOffset = lensNorm * sqrt(max(0.0, 1.0 - lensNorm * lensNorm * 0.5)) * uRefraction;

  vec2 flowUV = p + vec2(refrOffset, 0.0);
  float flow = sin(flowUV.y * 3.0 + loopT) + cos(flowUV.x * 2.5 - loopT * 1.2);
  float flowWave = sin(flowUV.x * 5.0 + flow + loopT) * (1.0 + midReact * 0.4);

  vec3 col = pal(flowWave * 0.25 * uIridescence + loopT * 0.15);
  float highlight = pow(clamp(1.0 - abs(lensNorm), 0.0, 1.0), 12.0);
  col += vec3(0.9, 0.95, 1.0) * highlight * (1.2 + midReact * 1.2);

  float edgeShadow = smoothstep(0.48, 0.4, abs(ribCoord));
  col *= edgeShadow;
  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(col, 1.0);
}
