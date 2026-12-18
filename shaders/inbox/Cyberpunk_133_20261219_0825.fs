/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "bloomGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.75, 1.0] }
  ]
}*/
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
  if (r < 0.01) { gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0); return; }

  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass + 0.2);
  float loopNorm = fract(TIME * speed * 0.125);
  float zTravel = loopNorm * 4.0;

  vec3 accumColor = vec3(0.0);
  float invR = 1.0 / (r + 0.15);

  for (int i = 0; i < 7; i++) {
    float fi = float(i) * gateDensity;
    float z = mod(fi - zTravel, 4.0);
    if (z <= 0.05) continue;

    float scale = (1.2 / z);
    vec2 p = uv * scale;
    float angle = z * twistAmount + sin(fract(TIME * speed * 0.125) * 6.2831853) * 0.3;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    p = rot * p;

    float dHex = abs(sdHexagon(p, 0.75)) - 0.02;
    float glow = (0.018 / (max(dHex, 0.001) + 0.018)) * smoothstep(4.0, 1.0, z) * bloomGlow;
    vec3 gateCol = mix(cyanColor.rgb, magentaColor.rgb, fract(fi * 0.25 + hueShift));
    accumColor += gateCol * glow * (1.0 + beat * 0.5);
  }

  float floorGrid = abs(uv.y + 0.45) - 0.01;
  float floorGlow = 0.01 / (max(floorGrid, 0.001) + 0.02) * cyanColor.rgb.b * 0.4;
  accumColor += cyanColor.rgb * floorGlow;

  gl_FragColor = vec4(clamp(accumColor, 0.0, 1.0), 1.0);
}
