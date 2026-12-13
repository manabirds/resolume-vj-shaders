/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beatPulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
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
  float r = length(uv);
  if (r < 0.001) r = 0.001;
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tRad = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass) * beatPulse;

  vec3 col = vec3(0.0);
  float zScale = 1.0 / (r + 0.08);
  
  // Mirror symmetry & Tunnel ray perspective
  float z = zScale * 0.4 + tLoop * 6.0;
  float rotAngle = sin(z * 0.15 + tRad) * twist;
  mat2 rot = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
  vec2 tunnelUV = (rot * uv) * zScale;

  // Hexagonal Gates
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float gateZ = mod(z + fi * (1.8 / gateDensity), 6.0);
    float gateDist = abs(sdHexagon(tunnelUV * (0.35 + 0.05 * gateZ), 0.75 + beat * 0.15));
    float glow = 0.035 / (gateDist + 0.02) * laserGlow;
    vec3 gateCol = mix(hsv(0.52 + hueShift, 0.9, 1.0), hsv(0.85 + hueShift, 0.9, 1.0), fi / 6.0);
    col += gateCol * glow * smoothstep(6.0, 1.0, gateZ);
  }

  // X-wing concert laser fans
  float fan1 = abs(sin(a * 4.0 + sin(tRad) * 0.5));
  float laserBeam = 0.012 / (fan1 + 0.03) * laserGlow * smoothstep(0.05, 0.8, r);
  vec3 laserCol = hsv(0.95 + hueShift, 0.95, 1.0);
  col += laserCol * laserBeam * (1.0 + beat * 1.2);

  // Core flare
  col += hsv(0.55 + hueShift, 0.7, 1.0) * (0.015 / (r + 0.04)) * (1.0 + beat * 0.8);
  col = col / (1.0 + col * 0.7);

  gl_FragColor = vec4(col, 1.0);
}
