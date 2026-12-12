/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserFan", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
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

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.6;
  
  vec3 col = vec3(0.0);
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  
  // 3D Hexagonal Gates Tunnel
  for (int i = 1; i <= 8; i++) {
    float fi = float(i);
    float z = fract(fi / gateDensity - loopProgress);
    if (z > 0.02) {
      float scale = z * 2.2 * (1.0 + beatPulse * 0.15);
      vec2 p = uv / scale;
      float d = abs(sdHexagon(p, 0.75)) * scale;
      float beamGlow = (0.012 / (d + 0.015)) * glowIntensity * (1.0 - z);
      vec3 gateCol = mix(primaryColor.rgb, accentColor.rgb, sin(fi * 1.5 + loopProgress * 6.2831853) * 0.5 + 0.5);
      col += gateCol * beamGlow;
    }
  }
  
  // Symmetric Concert Laser Fans
  if (laserFan > 0.01) {
    float laserA = abs(sin(angle * 6.0 + sin(loopProgress * 6.2831853) * 1.2));
    float laserRamp = smoothstep(0.92, 0.999, laserA) * smoothstep(0.05, 0.6, r);
    vec3 lCol = mix(accentColor.rgb, primaryColor.rgb, sin(angle * 2.0) * 0.5 + 0.5);
    col += lCol * laserRamp * (1.6 + beatPulse * 1.2) * laserFan;
  }
  
  // Center Core Energy
  col += primaryColor.rgb * (0.015 / (r + 0.02)) * (0.8 + beatPulse);
  
  // Hue shift & Highlight tone compression
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  col = col / (1.0 + col * 0.4);
  
  // Layer 3 overlay alpha calculation
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
