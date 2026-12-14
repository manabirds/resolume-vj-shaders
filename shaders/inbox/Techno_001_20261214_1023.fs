/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Heavy Metal Industrial Blast Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "trussDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "steelColor", "TYPE": "color", "DEFAULT": [0.25, 0.28, 0.32, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Sliding brutalist blast gates
  float openOffset = (sin(loopRad) * 0.5 + 0.5) * gateOpening + beatPulse * 0.05;
  vec2 p = uv;
  p.x = abs(p.x) - openOffset;

  // Steel panel SDF normal
  float panelSDF = p.x - 0.15;
  vec3 norm = normalize(vec3(panelSDF > 0.0 ? 0.4 : -0.4, sin(p.y * trussDensity * 3.14159) * 0.3, 0.85));
  vec3 lightDir = normalize(vec3(cos(loopRad), 0.5, 0.6));

  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0,0,1)), 0.0), 16.0);
  vec3 gateCol = steelColor.rgb * (diff * 0.8 + 0.2) + vec3(0.9) * spec * 0.5;
  gateCol *= smoothstep(0.0, 0.02, panelSDF);

  // Structural cross truss ribs
  vec2 ribUV = fract(vec2(p.x * 2.0, p.y * trussDensity)) - 0.5;
  float trussLine = min(abs(ribUV.x + ribUV.y), abs(ribUV.x - ribUV.y));
  float trussMask = smoothstep(0.04, 0.01, trussLine) * step(0.15, p.x);
  gateCol += steelColor.rgb * 1.5 * trussMask;

  // Central neon laser line
  float laserDist = abs(uv.x);
  float laser = 0.005 / (laserDist * laserDist + 0.0004) * glowIntensity;
  laser *= (0.8 + 0.6 * beatPulse);
  vec3 finalCol = gateCol + laserColor.rgb * laser;

  finalCol = applyHue(finalCol, hueShift);
  finalCol = finalCol / (1.0 + finalCol * 0.5);
  gl_FragColor = vec4(finalCol, 1.0);
}
