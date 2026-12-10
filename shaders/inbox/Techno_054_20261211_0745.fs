/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Heavy Blast Gate & Industrial Truss VJ Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.05, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.25, 0.28, 0.32, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.3;

  float openOffset = (gateOpening + 0.15 * sin(tLoop) + beat * 0.1);
  vec2 uvTop = uv - vec2(0.0, 0.45 + openOffset);
  vec2 uvBot = uv + vec2(0.0, 0.45 + openOffset);

  float gateT = sdBox(uvTop, vec2(0.8, 0.35));
  float gateB = sdBox(uvBot, vec2(0.8, 0.35));
  float gate = min(gateT, gateB);

  float ribs = abs(sin(uv.x * 24.0)) * 0.05;
  float gateSurface = gate + ribs;

  vec2 lPos = vec2(cos(tLoop) * 0.7, sin(tLoop * 0.5) * 0.4);
  float lDist = length(uv - lPos);
  float spec = pow(max(1.0 - lDist * 1.5, 0.0), 16.0 / metalRoughness) * 1.2;

  vec3 col = vec3(0.0);
  if (gateSurface < 0.0) {
    float edgeRim = smoothstep(-0.04, 0.0, gateSurface);
    col = metalColor.rgb * (0.6 + 0.4 * abs(sin(uv.x * 40.0))) + vec3(spec * 0.5);
    col += vec3(edgeRim * 0.6);
  }

  float laserY1 = abs(uv.y - 0.02);
  float laserY2 = abs(uv.y + 0.02);
  float laserBeam = min(laserY1, laserY2);
  float glow = 0.005 / (laserBeam + 0.007) * laserGlow;

  float truss = abs(abs(uv.x) - abs(uv.y) * 1.5) - 0.008;
  float trussGlow = 0.003 / (abs(truss) + 0.008);

  col += laserColor.rgb * (glow * (1.2 + beat * 1.5) + trussGlow * 0.5);

  float h = fract(hueShift);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));
  col = mix(col, col * rainbow, 0.15);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
