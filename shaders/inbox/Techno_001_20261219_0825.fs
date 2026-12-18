/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentHue", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass + 0.2);

  float openOffset = (gateOpening + sin(loopAngle) * 0.1) * (1.0 + beat * 0.3);
  vec2 uvL = uv + vec2(openOffset, 0.0);
  vec2 uvR = uv - vec2(openOffset, 0.0);

  float dL = sdBox(uvL - vec2(-0.6, 0.0), vec2(0.35, 0.8));
  float dR = sdBox(uvR - vec2(0.6, 0.0), vec2(0.35, 0.8));
  float dGate = min(dL, dR);

  vec2 pRep = vec2(mod(uv.x + 0.1, 0.25) - 0.125, uv.y);
  float dTruss = sdBox(pRep, vec2(0.015, 0.75));

  float metalMask = smoothstep(0.015, 0.0, dGate);
  vec3 lightDir = normalize(vec3(cos(loopAngle), 0.6, 0.8));
  float spec = pow(max(dot(reflect(-lightDir, vec3(0.0, 0.0, 1.0)), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  vec3 metalCol = vec3(0.15, 0.16, 0.18) + vec3(spec * 0.35);

  float dCenterLaser = abs(uv.x) - 0.005;
  float laserCore = (0.004 / (max(dCenterLaser, 0.0005) + 0.004)) * laserGlow * (1.0 + beat * 0.8);
  float dHorizLaser = abs(uv.y) - 0.004;
  laserCore += (0.003 / (max(dHorizLaser, 0.0005) + 0.003)) * laserGlow * 0.6;

  vec3 lCol = laserColor.rgb;
  if (accentHue > 0.01) lCol = 0.5 + 0.5 * cos(accentHue * 6.2831853 + vec3(0.0, 2.0, 4.0));
  vec3 col = metalCol * metalMask + lCol * laserCore + vec3(smoothstep(0.01, 0.0, dTruss) * 0.3);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
