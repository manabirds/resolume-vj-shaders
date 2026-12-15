/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "twistDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neon1", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.7, 1.0] },
    { "NAME": "neon2", "TYPE": "color", "DEFAULT": [0.7, 0.0, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Swirling vortex coordinates
  float twist = a + twistDensity * log(r + 0.1) - timeAng * 0.75;
  vec2 warpUV = vec2(cos(twist), sin(twist)) * (r + bassPulse * 0.08);

  // Multi-frequency plasma layers
  float p1 = sin(warpUV.x * 4.0 + timeAng) + cos(warpUV.y * 4.0 - timeAng);
  float p2 = sin((warpUV.x + warpUV.y) * 3.0 + p1 + timeAng * 0.5);
  float p3 = cos(r * 8.0 - p2 * 1.5 + timeAng);

  float wave = 0.5 + 0.5 * sin(p1 + p2 + p3);
  
  // Vibrant dual palette with cycling hue
  float colFactor = fract(wave + hueShift + timeAng * 0.08);
  vec3 cA = mix(neon1.rgb, vec3(1.0, 0.2, 0.8), 0.5);
  vec3 cB = mix(neon2.rgb, vec3(0.1, 0.8, 1.0), 0.5);
  vec3 plasmaCol = mix(cA, cB, colFactor);

  // Intense center core & glowing ridges
  float ridge = smoothstep(0.4, 0.9, wave) * pulseGlow;
  float core = 0.01 / (r + 0.02) * (1.0 + bassPulse * 1.5);
  
  vec3 col = plasmaCol * (0.3 + ridge * 1.1) * colorSaturation;
  col += vec3(1.0) * core * 0.4;

  // Soft edge compression
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
