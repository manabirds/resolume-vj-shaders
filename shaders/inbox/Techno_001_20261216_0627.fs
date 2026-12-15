/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Techno Brutalist Metal Gate",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.2, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float sceneSDF(vec3 p, float slide, float bass) {
  vec3 q = p;
  q.z = mod(q.z + 2.0, 4.0) - 2.0;
  float centralVoid = max(0.0, 0.9 - length(p.xy));
  float leftDoor = boxSDF(q - vec3(-1.4 - slide, 0.0, 0.0), vec3(0.55, 1.8, 0.35));
  float rightDoor = boxSDF(q - vec3(1.4 + slide, 0.0, 0.0), vec3(0.55, 1.8, 0.35));
  float doors = min(leftDoor, rightDoor);
  float frameTop = boxSDF(q - vec3(0.0, 1.6, 0.0), vec3(2.2, 0.25, 0.45));
  float frameBottom = boxSDF(q - vec3(0.0, -1.6, 0.0), vec3(2.2, 0.25, 0.45));
  float pillars = min(boxSDF(q - vec3(-2.2, 0.0, 0.0), vec3(0.3, 2.0, 0.5)),
                      boxSDF(q - vec3(2.2, 0.0, 0.0), vec3(0.3, 2.0, 0.5)));
  float arch = min(doors, min(frameTop, min(frameBottom, pillars)));
  return max(arch, -centralVoid + 0.1) - bass * 0.02;
}

vec3 calcNormal(vec3 p, float slide, float bass) {
  vec2 e = vec2(0.002, -0.002);
  return normalize(e.xyy * sceneSDF(p + e.xyy, slide, bass) +
                   e.yyx * sceneSDF(p + e.yyx, slide, bass) +
                   e.yxy * sceneSDF(p + e.yxy, slide, bass) +
                   e.xxx * sceneSDF(p + e.xxx, slide, bass));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  float bass = audioBass * 0.4 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2;
  float slide = gateOpening * (0.35 + 0.35 * sin(loopTheta));

  vec3 ro = vec3(0.0, 0.0, -cycle * 8.0);
  vec3 rd = normalize(vec3(uv, 1.15));

  float t = 0.5;
  float d = 0.0;
  vec3 p = ro;
  int hit = 0;
  for(int i = 0; i < 38; i++) {
    p = ro + rd * t;
    d = sceneSDF(p, slide, bass);
    if (d < 0.003) { hit = 1; break; }
    t += max(d * 0.7, 0.015);
    if (t > 14.0) break;
  }

  vec3 col = vec3(0.02, 0.025, 0.035);
  if (hit == 1) {
    vec3 n = calcNormal(p, slide, bass);
    vec3 lightPos = ro + vec3(sin(loopTheta) * 1.5, cos(loopTheta * 2.0) * 0.8, 1.8);
    vec3 ld = normalize(lightPos - p);
    float diff = max(dot(n, ld), 0.0);
    vec3 halfV = normalize(ld - rd);
    float spec = pow(max(dot(n, halfV), 0.0), specularPower);
    float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
    float fog = exp(-t * 0.18);

    vec3 baseGunmetal = vec3(0.18, 0.21, 0.24);
    vec3 metal = baseGunmetal * (0.2 + 0.8 * diff) + vec3(0.85) * spec * (1.0 - metalRoughness);
    vec3 edgeLaser = mix(accentColor.rgb, laserColor.rgb, 0.5 + 0.5 * sin(p.z * 1.5 + loopTheta)) * rim * glowIntensity;
    col = mix(col, metal + edgeLaser, fog);
  }

  float laserCore = smoothstep(0.015, 0.001, abs(uv.x)) * (0.6 + bass * 0.4);
  col += laserColor.rgb * laserCore * glowIntensity * 0.9;
  col = hsv2rgb(vec3(fract(hueShift + 0.55), 0.8, 1.0)) * col.r * 0.25 + col * 0.85;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
