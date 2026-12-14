/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "trussRepeat", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Sliding heavy blast gates (symmetrical X-axis)
  float slide = sin(tLoop) * gateOpening + (beat * 0.08);
  float xPos = abs(uv.x) - (0.3 + slide);

  // Monolith panel step & grooves
  float panelMask = smoothstep(0.005, 0.0, -xPos);
  float groove = smoothstep(0.015, 0.005, abs(fract(uv.y * trussRepeat) - 0.5));
  float vertGroove = smoothstep(0.015, 0.005, abs(fract(xPos * 6.0) - 0.5));

  // 2.5D Lighting calculations for steel slabs
  vec3 n = normalize(vec3(sign(uv.x) * 0.6, (groove - 0.5) * 0.3, 0.75));
  vec3 lightDir = normalize(vec3(cos(tLoop * 2.0), sin(tLoop * 2.0), 0.8));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(n, halfV), 0.0, 1.0), 24.0);
  float rim = pow(1.0 - clamp(dot(n, viewDir), 0.0, 1.0), 2.5);

  vec3 steelCol = vec3(0.12, 0.14, 0.16) * (diff * 0.7 + 0.3) + vec3(spec * 0.9) + rim * 0.3;
  steelCol *= (1.0 - groove * 0.45) * (1.0 - vertGroove * 0.35);

  // Central High-voltage Laser Aperture
  float laserCore = smoothstep(0.012, 0.0, abs(xPos));
  float laserBeam = exp(-abs(uv.x) * 18.0) * smoothstep(0.6, 0.0, abs(uv.y)) * (1.0 + beat);

  vec3 finalCol = panelMask * steelCol;
  finalCol += laserCore * accentColor.rgb * laserGlow * 1.5;
  finalCol += laserBeam * accentColor.rgb * laserGlow * 0.8;

  // Pure black negative space for Layer 3 Add/Screen overlay
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
