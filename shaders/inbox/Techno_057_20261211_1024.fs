/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "hazardPattern", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.05, 1.0] },
    { "NAME": "gateSteelColor", "TYPE": "color", "DEFAULT": [0.25, 0.28, 0.32, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  float beatImpact = pow(0.5 + 0.5 * cos(phase * 6.2831853), 8.0) * (0.3 + 0.7 * audioBass);

  float slide = sin(tLoop) * 0.18 + beatImpact * 0.04;
  vec2 leftGate = uv - vec2(-gateOpening - slide, 0.0);
  vec2 rightGate = uv - vec2(gateOpening + slide, 0.0);

  float dLeft = sdBox(leftGate, vec2(0.45, 0.9));
  float dRight = sdBox(rightGate, vec2(0.45, 0.9));
  float gateD = min(dLeft, dRight);

  vec2 eps = vec2(0.004, 0.0);
  float dC = gateD;
  float dX = min(sdBox(leftGate + eps.xy, vec2(0.45, 0.9)), sdBox(rightGate + eps.xy, vec2(0.45, 0.9)));
  float dY = min(sdBox(leftGate + eps.yx, vec2(0.45, 0.9)), sdBox(rightGate + eps.yx, vec2(0.45, 0.9)));
  vec3 normal = normalize(vec3((dX - dC) / eps.x, (dY - dC) / eps.x, 0.35));

  vec3 lightPos = vec3(0.0, 0.3, 0.7);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + view);

  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(normal, halfV), 0.0), 28.0) * metallic;

  float stripes = fract((uv.x + uv.y * 1.5) * hazardPattern);
  vec3 hazard = mix(vec3(0.05), vec3(0.9, 0.75, 0.05), step(0.5, stripes));

  vec3 gateSurface = mix(gateSteelColor.rgb * diff + spec, hazard, step(0.85, abs(uv.y)) * 0.6);
  float gateMask = smoothstep(0.01, 0.0, gateD);

  float beamDist = abs(uv.y);
  float laserCore = (0.008 / (beamDist + 0.008)) * (1.0 + beatImpact * 1.5);
  float laserGlow = (0.04 / (beamDist + 0.08)) * (0.8 + 0.4 * audioHigh);

  float ribs = sin(uv.x * 40.0) * 0.5 + 0.5;
  vec3 bgArch = vec3(0.03, 0.035, 0.045) * ribs;

  vec3 col = bgArch;
  col = mix(col, gateSurface, gateMask);
  col += laserColor.rgb * (laserCore + laserGlow) * glowIntensity;

  float doorEdge = smoothstep(0.015, 0.0, abs(gateD)) * 1.5;
  col += laserColor.rgb * doorEdge;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
