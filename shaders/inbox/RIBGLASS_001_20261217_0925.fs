/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 irid(float v, float hue) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0) * v + vec3(0.0, 0.33, 0.67) + hue));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  // Cylindrical fluted rib lens profile
  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float lensNorm = sin(ribCoord * 3.1415926);
  float refractOffset = lensNorm * uRefraction;

  vec2 sampleUV = uv + vec2(refractOffset, 0.0);
  float audioPulse = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 0.4;

  // Liquid flow light layers
  float flow1 = sin(sampleUV.y * 3.0 + sampleUV.x * 2.0 + t);
  float flow2 = cos(sampleUV.x * 4.0 - sampleUV.y * 2.5 - t * 0.7);
  float combined = (flow1 + flow2) * 0.5 * uIridescence;

  vec3 col = irid(combined + audioPulse, hueShift);

  // Flute specular highlight
  float spec = pow(max(1.0 - abs(ribCoord * 2.0), 0.0), 16.0);
  col += vec3( spec * 0.65 );

  col = col / (1.0 + col * 0.45);
  gl_FragColor = vec4(col, 1.0);
}
