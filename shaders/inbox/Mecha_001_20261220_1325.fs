/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sci-Fi Plasma Reactor Core",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCoreGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float gearSDF(vec2 p, float r, float teeth, float speed) {
  float a = atan(p.y, p.x) + speed;
  float d = length(p) - r;
  d += sin(a * teeth) * 0.02;
  return abs(d) - 0.015;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float surge = pow(clamp(uAudioReact + audioBass, 0.0, 1.0), 2.5) * 2.0;

  vec3 col = vec3(0.0);
  float g1 = gearSDF(uv, 0.35, 16.0, t);
  float g2 = gearSDF(uv, 0.24, 12.0, -t * 1.33);
  float g3 = gearSDF(uv, 0.15, 8.0, t * 2.0);

  col += vec3(0.4, 0.7, 1.0) * smoothstep(0.012, 0.002, g1);
  col += vec3(1.0, 0.6, 0.1) * smoothstep(0.012, 0.002, g2);
  col += vec3(0.2, 0.9, 0.8) * smoothstep(0.012, 0.002, g3);

  float coreD = length(uv);
  float core = (0.015 * (1.0 + surge) * uCoreGlow) / (coreD * coreD * 30.0 + 0.002);
  vec3 coreCol = mix(vec3(0.1, 0.8, 1.0), vec3(1.0, 0.9, 0.6), clamp(surge * 0.5, 0.0, 1.0));
  col += coreCol * core;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
