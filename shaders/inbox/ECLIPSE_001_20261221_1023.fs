/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black Hole Eclipse Accretion Disk",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = fract(TIME * uSpeed / 8.0) * 6.2831853;
  float audioBurst = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  // Relativistic gravitational swirl
  float swirlAngle = theta + uSwirl / max(r, 0.05) - t;
  float filaments = sin(swirlAngle * 6.0) * cos(swirlAngle * 3.0 + r * 14.0);
  filaments = 0.5 + 0.5 * filaments;

  // Accretion disk glow with exponential falloff
  float coronaFalloff = exp(-abs(r - uRadius) * uCorona) * (1.0 + audioBurst * 1.5);
  float eventHorizonMask = smoothstep(uRadius, uRadius + 0.02, r);

  // Plasma photon ring & disk colors (Cyan, Gold, White)
  vec3 plasmaCol = mix(vec3(0.05, 0.8, 1.0), vec3(1.0, 0.75, 0.2), sin(swirlAngle) * 0.5 + 0.5);
  plasmaCol = mix(plasmaCol, vec3(1.0), filaments * 0.6);

  vec3 col = plasmaCol * (coronaFalloff * filaments * 1.8 + exp(-abs(r - uRadius) * 45.0) * 2.0);
  col *= eventHorizonMask;

  // Black floor cut & tone mapping
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
