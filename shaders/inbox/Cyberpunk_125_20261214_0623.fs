/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Laser Fan & Neon Gates",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fanCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 13.0 },
    { "NAME": "spread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.55, 1.0] }
  ]
}*/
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

  vec2 p = uv;
  p.x = abs(p.x);

  vec3 col = vec3(0.0);
  float numBeams = floor(fanCount);
  for (float i = 0.0; i < 12.0; i++) {
    if (i >= numBeams) break;
    float angle = (i / numBeams) * spread * 0.7 + sin(t + i * 0.5) * 0.15;
    vec2 dir = vec2(cos(angle), sin(angle));
    float dist = abs(p.x * dir.y - p.y * dir.x);
    float beam = 0.005 / (dist + 0.004) * smoothstep(1.5, 0.0, length(p));
    vec3 cBeam = mix(laserColor.rgb, accentColor.rgb, i / numBeams);
    col += cBeam * beam * (0.8 + beat * 0.6);
  }

  float z = mod(-TIME * speed * 1.5, 1.0 / gateRepeat);
  for (float j = 0.0; j < 4.0; j++) {
    float depth = (j / 4.0) + z;
    float sz = 0.15 / (depth + 0.15);
    vec2 q = abs(uv) * sz;
    float hex = max(q.x * 0.866025 + q.y * 0.5, q.y) - 0.6;
    float edge = smoothstep(0.04, 0.0, abs(hex)) * (1.0 - depth);
    vec3 cGate = mix(accentColor.rgb, laserColor.rgb, depth);
    col += cGate * edge * (1.2 + beat * 0.8);
  }

  col *= glowIntensity;
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
