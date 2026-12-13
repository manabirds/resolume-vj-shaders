/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentLaserColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  float slide = sin(t) * 0.18 + beat * 0.08;
  vec2 pSym = vec2(abs(uv.x) - 0.48 - slide, uv.y);
  float dPillar = sdBox(pSym, vec2(gateWidth * 0.35, 0.85));
  float dBevel = sdBox(pSym + vec2(0.04, 0.0), vec2(gateWidth * 0.28, 0.78));

  float nX = (sdBox(pSym + vec2(0.01, 0.0), vec2(gateWidth * 0.35, 0.85)) - dPillar) / 0.01;
  float nY = (sdBox(pSym + vec2(0.0, 0.01), vec2(gateWidth * 0.35, 0.85)) - dPillar) / 0.01;
  vec3 norm = normalize(vec3(nX, nY, 1.0));

  vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 1.0));
  float spec = pow(max(dot(norm, lightDir), 0.0), 16.0 * metalRoughness);
  float diff = max(dot(norm, lightDir), 0.0);

  vec3 metalCol = vec3(0.0);
  if (dPillar < 0.0) {
    float panelLines = step(0.08, fract(uv.y * 12.0));
    metalCol = (vec3(0.12, 0.13, 0.15) * diff + spec * vec3(0.6)) * (0.7 + 0.3 * panelLines);
    if (dBevel > -0.02) metalCol += vec3(0.28, 0.3, 0.35);
  }

  vec3 laserCol = accentLaserColor.rgb;
  if (hueShift > 0.01) {
    laserCol = 0.5 + 0.5 * cos(6.2831853 * (hueShift + vec3(0.0, 0.33, 0.67)));
  }
  float beamDist = abs(uv.x) - (0.48 + slide - gateWidth * 0.35);
  float laserCore = 0.008 / (max(abs(beamDist), 0.001) + 0.015);
  laserCore += 0.005 / (max(abs(uv.y), 0.001) + 0.03) * (0.8 + 0.5 * audioHigh);
  vec3 laser = laserCol * laserCore * laserGlow;

  vec3 col = metalCol + laser;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
