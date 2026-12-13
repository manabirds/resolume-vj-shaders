/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Metal Industrial Gate",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
float mapGate(vec2 p, float open) {
  vec2 ap = abs(p);
  float slab = max(ap.x - (gateWidth + open), ap.y - 0.9);
  float notch = max(ap.x - (gateWidth * 0.5 + open), ap.y - 0.25);
  float panels = abs(sin(p.y * 12.0)) - 0.2;
  return max(max(-notch, slab), panels * 0.05);
}

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float open = abs(sin(t)) * 0.35 + beat * 0.1;
  float d = mapGate(uv, open);

  vec2 e = vec2(0.005, 0.0);
  vec3 norm = normalize(vec3(
    mapGate(uv + e.xy, open) - mapGate(uv - e.xy, open),
    mapGate(uv + e.yx, open) - mapGate(uv - e.yx, open),
    0.04
  ));

  vec3 lightPos = vec3(cos(t * 1.5) * 0.8, sin(t * 1.5) * 0.5, 0.6);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  float diff = max(dot(norm, lDir), 0.0);
  vec3 h = normalize(lDir + viewDir);
  float spec = pow(max(dot(norm, h), 0.0), specularPower);

  vec3 gunmetal = vec3(0.18, 0.20, 0.22) * diff + vec3(0.8) * spec * 0.6;
  float mask = smoothstep(0.01, -0.01, d);
  vec3 col = gunmetal * mask;

  float laserX = abs(uv.x) - (open + 0.02);
  float laserBeam = 0.008 / (abs(laserX) + 0.006) * smoothstep(0.9, 0.0, abs(uv.y));
  float seamGlow = smoothstep(0.02, 0.0, abs(d)) * 0.8;

  vec3 laser = mix(laserColor.rgb, accentColor.rgb, sin(uv.y * 4.0 + t) * 0.5 + 0.5);
  col += laser * (laserBeam + seamGlow) * laserGlow * (1.0 + beat * 0.8);

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
