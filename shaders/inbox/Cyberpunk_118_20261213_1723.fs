/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Festival Neon Laser Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "tunnelLayers", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "cyanNeon", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaNeon", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  return max(abs(p.x) * 0.8660254 + p.y * 0.5, p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  vec3 finalColor = vec3(0.0);
  float nLayers = floor(tunnelLayers);

  for(int i = 0; i < 10; i++) {
    if(float(i) >= nLayers) break;
    float fi = float(i);
    float zProgress = fract(fi / nLayers - (TIME * speed * 0.5));
    float scale = 0.05 + zProgress * 2.5;
    vec2 gateP = uv / scale;
    float d = abs(hexDist(gateP) - 0.55);
    float thickness = 0.015 * (1.0 + beat * 0.5);
    float line = thickness / (d + 0.005);
    vec3 c = mix(cyanNeon.rgb, magentaNeon.rgb, fract(fi * 0.3 + sin(loopTime)));
    finalColor += c * line * smoothstep(0.05, 0.4, zProgress) * (1.0 - zProgress * 0.7);
  }

  vec2 symUV = vec2(abs(uv.x), uv.y);
  for(int j = 0; j < 4; j++) {
    float fj = float(j);
    float angle = 0.35 + fj * 0.28 * laserSpread + sin(loopTime + fj) * 0.12;
    vec2 laserDir = vec2(cos(angle), sin(angle));
    float dLaser = abs(dot(symUV - vec2(0.0, -0.4), vec2(-laserDir.y, laserDir.x)));
    float intensity = (0.002 / (dLaser + 0.003)) * (1.0 + beat * 0.8);
    vec3 lColor = (mod(fj, 2.0) < 1.0) ? cyanNeon.rgb : magentaNeon.rgb;
    finalColor += lColor * intensity;
  }

  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(finalColor);
    finalColor = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }

  finalColor *= glowIntensity;
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}
