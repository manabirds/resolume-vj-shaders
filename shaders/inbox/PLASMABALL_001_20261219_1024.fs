/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Radial Electric Plasma Ball (Layer 3 Overlay)",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float audioSpark = pow(clamp(uAudioHigh > 0.0 ? uAudioHigh : audioHigh, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) break;
    float fi = float(i);
    float baseAngle = (fi / uArcCount) * 6.2831853;
    float noiseOffset = sin(r * 18.0 - t * 4.0 + fi * 2.3) * (0.18 * uTurbulence * (1.0 + audioSpark));
    noiseOffset += cos(r * 32.0 + t * 6.0 + fi * 4.1) * (0.08 * uTurbulence);

    float arcAngle = baseAngle + sin(t * 1.5 + fi) * 0.3 + noiseOffset;
    float dTheta = abs(atan(sin(theta - arcAngle), cos(theta - arcAngle)));
    float arcGlow = (0.005 / (dTheta * r + 0.006)) * smoothstep(uRadius, 0.05, r);

    vec3 arcColor = mix(vec3(0.1, 0.5, 1.0), vec3(0.7, 0.1, 1.0), fi / uArcCount);
    col += arcGlow * arcColor;
  }

  float core = (0.02 / (r + 0.02)) * (1.2 + 2.0 * audioSpark);
  col += core * vec3(0.8, 0.9, 1.0);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(1.0));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
