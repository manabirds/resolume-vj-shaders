/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite Mirror Polygonal Neon Portal",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float regularPolySDF(vec2 p, float sides) {
  float a = atan(p.y, p.x) + 3.14159265;
  float r = 6.2831853 / sides;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopCycle = mod(TIME * uSpeed, 8.0) / 8.0;
  float loopTau = loopCycle * 6.2831853;
  float lowPulse = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  float sides = floor(uSides);

  // 12 Receding Neon Frames
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float zProg = fract(fi / 12.0 - loopCycle);
    float scale = exp(-zProg * 3.2) * (1.1 + lowPulse * 0.4);
    if (scale < 0.02) continue;

    float twist = fi * uTwist * 0.2 + loopTau;
    mat2 rotM = mat2(cos(twist), -sin(twist), sin(twist), cos(twist));
    vec2 p = rotM * (uv / scale);

    float d = abs(regularPolySDF(p, sides) - 0.45);
    float glow = (uFrameWidth / (d + 0.006)) * smoothstep(0.0, 0.2, zProg) * smoothstep(1.0, 0.7, zProg);

    vec3 frameCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fract(fi * 0.15 + loopTau * 0.1));
    frameCol = mix(frameCol, vec3(1.0, 1.0, 1.0), 0.3);
    col += frameCol * glow * 1.5;
  }

  // Audio flash boost & anti-blowout tonemap
  col *= (1.0 + lowPulse * 1.5);
  col = col / (col + vec3(1.0));

  // Pure black negative space clip
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
