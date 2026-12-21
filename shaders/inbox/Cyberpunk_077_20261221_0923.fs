/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "High-speed EDM Festival Neon Hexagon Tunnel [Layer4 / Main Visual Loop]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uTunnelDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.x) * 0.8660254 + p.y * 0.5, p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

  vec3 acc = vec3(0.01, 0.015, 0.025);
  for (int i = 1; i <= 8; i++) {
    float fi = float(i);
    float zProgress = fract(TIME * uSpeed * 0.35 + fi / 8.0);
    float z = 1.0 - zProgress;
    float scale = (1.0 / (z + 0.12)) * 0.22;
    vec2 p = uv / scale;
    float rot = tLoop * 0.2 + fi * 0.3;
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    p = m * p;
    float d = abs(hexDist(p) - 1.0) * scale;
    float beam = (0.0035 / (d + 0.005)) * uGlowIntensity * smoothstep(0.0, 0.3, zProgress);
    vec3 colHex = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.05, 0.6), fract(fi * 0.25 + tLoop * 0.1));
    acc += colHex * beam * (1.0 + bass * 1.5);
  }

  float laserX = abs(abs(uv.x) - abs(uv.y) * 1.4);
  float laserBeam = (0.0018 / (laserX + 0.006)) * exp(-r * 1.8) * uGlowIntensity;
  acc += vec3(0.1, 0.7, 1.0) * laserBeam * 1.4;

  acc = rgbHue(acc, hueShift);
  acc = acc / (acc + vec3(0.9));
  gl_FragColor = vec4(acc, 1.0);
}
