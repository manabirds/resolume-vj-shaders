/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.3;

  // Perfect 8-second time cycle
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float zSpeed = tLoop * 8.0;

  vec3 col = vec3(0.0);
  vec3 cyan = hsv2rgb(vec3(fract(0.5 + hueShift), 0.9, 1.0));
  vec3 magenta = hsv2rgb(vec3(fract(0.85 + hueShift), 0.95, 1.0));

  // High-speed 3D Perspective Hexagon Gates (Front-to-back loop)
  for (int i = 1; i <= 8; i++) {
    float fi = float(i);
    float z = mod(fi * gateRepeat - zSpeed, 8.0) + 0.15;
    float scale = tunnelFov / z;
    vec2 pHex = uv * scale;
    
    // Gate border SDF
    float dHex = abs(hexDist(pHex) - 0.75);
    float beam = glowWidth / (dHex + glowWidth * 0.5);
    beam *= smoothstep(8.0, 1.0, z); // z-fade

    vec3 gateCol = mix(cyan, magenta, fract(fi * 0.25));
    col += gateCol * beam * 0.25;
  }

  // Symmetrical Laser V-Fans
  vec2 mirrorUV = vec2(abs(uv.x), uv.y);
  float laser1 = abs(mirrorUV.y - mirrorUV.x * 0.8 + 0.1);
  float laser2 = abs(mirrorUV.y + mirrorUV.x * 0.6 - 0.2);
  col += cyan * (0.008 / (laser1 + 0.005)) * (laserIntensity + beat);
  col += magenta * (0.008 / (laser2 + 0.005)) * (laserIntensity + beat);

  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
