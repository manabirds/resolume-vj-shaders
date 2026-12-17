/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateOpen", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uBrushedMetal", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uLaserGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  float gateMotion = (0.5 + 0.5 * cos(t)) * 0.35 * uGateOpen;
  float audioKick = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.15;
  gateMotion += audioKick;

  vec3 col = vec3(0.0);
  vec3 lightDir = normalize(vec3(cos(t * 0.5), 0.6, sin(t * 0.5)));

  // Left & Right sliding blast monoliths
  float leftGate = -uv.x - gateMotion - 0.15;
  float rightGate = uv.x - gateMotion - 0.15;
  float gateMask = max(step(leftGate, 0.0), step(rightGate, 0.0));

  // Surface ribbing & industrial grooves
  float rib = cos(uv.y * 30.0);
  vec3 n = normalize(vec3(0.0, rib * 0.4, 0.9));
  float diff = max(dot(n, lightDir), 0.12);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * uBrushedMetal;
  vec3 metalCol = (vec3(0.2, 0.23, 0.26) * diff + spec * vec3(0.7, 0.8, 0.9)) * (1.0 - gateMask);

  // Heavy border bevel
  float leftEdge = abs(uv.x + gateMotion + 0.15);
  float rightEdge = abs(uv.x - gateMotion - 0.15);
  float edgeLine = min(leftEdge, rightEdge);
  float bevelGlow = exp(-edgeLine * 50.0);
  vec3 neonCyan = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.15, 0.2), hueShift);
  metalCol += neonCyan * bevelGlow * uLaserGain;

  // Central Industrial Laser Grid between gates
  float centerLaser = exp(-abs(uv.x) * 40.0) * step(leftGate, 0.0) * step(rightGate, 0.0);
  centerLaser += exp(-abs(fract(uv.y * 10.0 + t) - 0.5) * 30.0) * 0.5;
  col = metalCol + neonCyan * centerLaser * uLaserGain * 1.5;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
