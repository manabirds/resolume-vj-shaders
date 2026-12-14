/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Techno Brutalist Blast Gate",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "panelDetail", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mapGate(vec2 p, float open) {
  vec2 ap = abs(p);
  float gateH = ap.x - open;
  float beams = abs(fract(ap.y * panelDetail) - 0.5) - 0.18;
  float plate = max(gateH, beams);
  float frame = max(ap.x - 1.25, ap.y - 0.95);
  return min(plate, frame);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float curOpen = gateOpening * (0.7 + 0.3 * sin(t) + 0.25 * audioBass);

  vec2 eps = vec2(0.003, 0.0);
  float d = mapGate(uv, curOpen);
  vec3 n = normalize(vec3(
    mapGate(uv + eps.xy, curOpen) - mapGate(uv - eps.xy, curOpen),
    mapGate(uv + eps.yx, curOpen) - mapGate(uv - eps.yx, curOpen),
    0.05
  ));

  vec3 lp = vec3(0.6 * cos(t), 0.5 * sin(t * 2.0), 0.7);
  vec3 ld = normalize(lp - vec3(uv, 0.0));
  float diff = max(dot(n, ld), 0.0);
  vec3 vd = vec3(0.0, 0.0, 1.0);
  vec3 hd = normalize(ld + vd);
  float spec = pow(max(dot(n, hd), 0.0), 32.0 / metallicRoughness);

  vec3 col = vec3(0.02, 0.025, 0.03);
  if (d < 0.0) {
    vec3 baseGunmetal = vec3(0.18, 0.2, 0.23);
    col = baseGunmetal * (0.3 + 0.7 * diff) + vec3(0.9) * spec * 0.8;
  }

  float edge = 1.0 - smoothstep(0.0, 0.015, abs(d));
  float laserBeam = 1.0 - smoothstep(0.0, 0.02, abs(uv.x));
  vec3 accent = hsv2rgb(vec3(fract(hueShift + 0.02), 0.95, 1.0)) * accentColor.rgb;
  col += accent * edge * (0.8 + 0.4 * beat);
  col += accent * laserBeam * laserGlow * (0.5 + audioBass * 0.8);

  float rim = pow(1.0 - max(dot(n, vd), 0.0), 2.5);
  col += accent * rim * 0.4;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
