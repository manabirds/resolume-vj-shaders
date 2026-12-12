/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "colorFlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "waveFrequency", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "flowColor1", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.55, 1.0] },
    { "NAME": "flowColor2", "TYPE": "color", "DEFAULT": [0.0, 0.75, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Vortex spiral domain warping
  float twistAngle = a + r * vortexTwist - t;
  vec2 warpedUV = vec2(cos(twistAngle), sin(twistAngle)) * r;

  float v1 = sin(warpedUV.x * waveFrequency + tCirc.x * 2.0);
  float v2 = cos(warpedUV.y * waveFrequency + tCirc.y * 2.0);
  float v3 = sin((warpedUV.x + warpedUV.y) * waveFrequency * 0.75 + t);
  float plasma = (v1 + v2 + v3) / 3.0;

  float audioPulse = audioBass * 0.25;
  vec3 col = mix(flowColor1.rgb, flowColor2.rgb, plasma * 0.5 + 0.5 + audioPulse);

  // Neon Iridescent Aurora Wave Overlay
  float waveBand = sin(r * 12.0 - t * 2.0 + plasma * 3.0);
  waveBand = pow(max(0.0, waveBand), 3.0) * glowGain;
  col += vec3(waveBand * 0.5) * flowColor2.rgb;

  // Center softening to sit cleanly behind logos
  col *= smoothstep(0.05, 0.45, r) * 0.85 + 0.15;

  vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift + plasma * colorFlow));
  col = mix(col, col * hCol * 1.3, 0.4);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
