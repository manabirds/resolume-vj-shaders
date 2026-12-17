/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Architectural Industrial Gates for Layer 4 Main Visual",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentLaser", "TYPE": "color", "DEFAULT": [1.0, 0.12, 0.05, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  float zTravel = loopProgress * 4.0;
  vec2 gv = uv;
  gv.y += sin(uv.x * 2.0 + tLoop) * 0.08;

  float colId = floor(gv.x * pillarDensity);
  vec2 lv = vec2(fract(gv.x * pillarDensity) - 0.5, gv.y);

  float openAnim = 0.18 + 0.1 * sin(colId * 1.5 + tLoop) + audioBass * 0.12;
  float topGate = sdBox(lv - vec2(0.0, openAnim + 0.35), vec2(0.42, 0.3));
  float btmGate = sdBox(lv + vec2(0.0, openAnim + 0.35), vec2(0.42, 0.3));
  float pillar = min(topGate, btmGate);

  vec3 lightPos = vec3(0.5 * cos(lightAngle * 6.2831853 + tLoop), 0.3 * sin(tLoop), 0.7);
  vec3 n = normalize(vec3(lv.x * 2.0, sign(lv.y) * 0.6, 0.45));
  vec3 lDir = normalize(lightPos - vec3(lv, 0.0));
  float diff = max(dot(n, lDir), 0.0);
  vec3 h = normalize(lDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(n, h), 0.0), 24.0) * specularGlow;

  vec3 gunmetal = vec3(0.18, 0.2, 0.22) * diff + vec3(0.7, 0.75, 0.8) * spec;
  float pillarMask = smoothstep(0.01, 0.0, pillar);
  vec3 finalColor = gunmetal * pillarMask;

  float truss = abs(abs(lv.x) - abs(lv.y) * 0.6) - 0.015;
  finalColor += vec3(0.08, 0.09, 0.1) * smoothstep(0.008, 0.0, truss) * (1.0 - pillarMask);

  float laserY = sin(tLoop * 2.0 + colId) * openAnim * 0.8;
  float laserDist = abs(lv.y - laserY);
  float laserLine = smoothstep(0.008, 0.0, laserDist);
  float laserGlow = exp(-laserDist * 28.0) * 0.8;
  vec3 laser = accentLaser.rgb * (laserLine * 2.0 + laserGlow) * (1.0 + audioMed * 1.5);

  finalColor += laser * (1.0 - pillarMask * 0.7);

  if (hueShift > 0.001) {
    float a = hueShift * 6.2831853;
    mat2 rot = mat2(cos(a), -sin(a), sin(a), cos(a));
    finalColor.rg = rot * finalColor.rg;
    finalColor = abs(finalColor);
  }

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
