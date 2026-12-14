/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beatPulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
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

float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), p.x * 0.8660254 + p.y * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float bPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * beatPulse + audioBass * 0.5;

  vec3 col = vec3(0.0);
  vec3 c1 = primaryColor.rgb;
  vec3 c2 = secondaryColor.rgb;

  // Perspective Neon Hexagon Gates
  float r = length(uv);
  if (r > 0.001) {
    for (int i = 0; i < 9; i++) {
      float fi = float(i);
      float z = mod(fi * 0.35 - loopTime * 1.5 * gateDensity, 3.15) + 0.05;
      vec2 guv = uv * (z * 2.2);
      float dHex = abs(hexDist(guv) - 0.75);
      float gateGlow = (0.012 / (dHex + 0.008)) * (1.0 / z) * glowIntensity;
      vec3 gCol = mix(c1, c2, 0.5 + 0.5 * sin(fi * 1.5 + t));
      col += gCol * gateGlow * (0.6 + bPulse * 0.4);
    }
  }

  // Symmetric EDM Concert Lasers
  vec2 luv = vec2(abs(uv.x), uv.y + 0.35);
  float angle = atan(luv.x, luv.y * laserSpread);
  float beams = pow(abs(cos(angle * 12.0 + sin(t) * 2.0)), 28.0);
  float laserFade = smoothstep(1.3, 0.05, length(luv));
  col += c2 * beams * laserFade * glowIntensity * 1.6;

  // Central Stargate core flare
  col += c1 * (0.02 / (r + 0.04)) * (1.0 + bPulse);

  // Hue shift
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
