/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "panelComplexity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.2, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p, float tCycle, float kick) {
  float zRep = 4.0;
  p.z = mod(p.z + 0.5 * zRep, zRep) - 0.5 * zRep;
  float open = gateOpening + 0.25 * sin(tCycle) + kick * 0.15;
  vec3 pLeft = p - vec3(-1.8 - open, 0.0, 0.0);
  vec3 bLeft = abs(pLeft) - vec3(1.2, 2.5, 0.6);
  float dLeft = length(max(bLeft, 0.0)) + min(max(bLeft.x, max(bLeft.y, bLeft.z)), 0.0);
  vec3 pRight = p - vec3(1.8 + open, 0.0, 0.0);
  vec3 bRight = abs(pRight) - vec3(1.2, 2.5, 0.6);
  float dRight = length(max(bRight, 0.0)) + min(max(bRight.x, max(bRight.y, bRight.z)), 0.0);
  float dGate = min(dLeft, dRight);
  float rib = 0.08 * sin(p.y * panelComplexity) * sin(p.z * 12.0);
  return dGate + rib;
}

vec3 calcNormal(vec3 p, float tCycle, float kick) {
  vec2 e = vec2(0.003, 0.0);
  return normalize(vec3(
    map(p + e.xyy, tCycle, kick) - map(p - e.xyy, tCycle, kick),
    map(p + e.yxy, tCycle, kick) - map(p - e.yxy, tCycle, kick),
    map(p + e.yyx, tCycle, kick) - map(p - e.yyx, tCycle, kick)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5);
  float camZ = tLoop * 4.0;
  vec3 ro = vec3(0.0, 0.0, camZ);
  vec3 rd = normalize(vec3(uv, 1.1));

  float tDist = 0.2;
  float d = 0.0;
  for(int i = 0; i < 38; i++) {
    vec3 p = ro + rd * tDist;
    d = map(p, tCycle, kick);
    if (d < 0.005 || tDist > 16.0) break;
    tDist += d * 0.75;
  }

  vec3 col = vec3(0.02, 0.025, 0.035);
  if (tDist < 16.0) {
    vec3 hit = ro + rd * tDist;
    vec3 N = calcNormal(hit, tCycle, kick);
    vec3 lightPos = vec3(1.5 * cos(tCycle), 1.2 * sin(tCycle), camZ + 1.2);
    vec3 L = normalize(lightPos - hit);
    float diff = max(dot(N, L), 0.0);
    vec3 V = -rd;
    vec3 H = normalize(L + V);
    float spec = pow(max(dot(N, H), 0.0), 32.0);
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);

    vec3 metalCol = vec3(0.2, 0.22, 0.26);
    vec3 neon = neonColor.rgb;
    vec3 accent = accentColor.rgb;
    if (hueShift > 0.001) {
      neon = hsv2rgb(neon + vec3(hueShift, 0.0, 0.0));
      accent = hsv2rgb(accent + vec3(hueShift, 0.0, 0.0));
    }
    col = metalCol * (diff * 0.8 + 0.15) + spec * vec3(0.9) * 0.8;
    col += rim * neon * glowIntensity * 0.9;
    float panelLines = step(0.85, sin(hit.y * panelComplexity + hit.z * 3.0));
    col += panelLines * accent * 0.6;
    col = mix(col, vec3(0.02, 0.025, 0.035), smoothstep(4.0, 15.0, tDist));
  }
  col += neonColor.rgb * kick * 0.12 * (1.0 - length(uv));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
