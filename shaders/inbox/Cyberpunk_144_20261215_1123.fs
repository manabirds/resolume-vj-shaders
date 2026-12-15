/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "tunnelFOV", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "bloomPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "neonA", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "neonB", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.55, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdRegularPolygon(vec2 p, float r, int n) {
  float an = 6.2831853 / float(n);
  float a = atan(p.x, p.y) + an * 0.5;
  float bn = floor(a / an);
  p = rot2D(-bn * an) * p;
  return abs(p.y - r);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float timeAng = loopProgress * 6.2831853;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Perspective camera coordinates
  vec2 p = uv * tunnelFOV;
  vec3 col = vec3(0.0);
  int sides = int(floor(gateSegments));

  // 12 Depth planes moving toward viewer with seamless loop wrapping
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    // Depth wrap from 0.05 to 4.0
    float z = mod(fi * 0.35 - loopProgress * 4.2, 4.2);
    if (z < 0.08) z += 4.2;
    
    // Perspective scale
    float scale = 1.0 / z;
    vec2 gateUV = p * z;
    
    // Twist tunnel
    float twist = z * 0.2 + timeAng * 0.25;
    gateUV = rot2D(twist) * gateUV;

    float gateDist = sdRegularPolygon(gateUV, 0.75 + bassKick * 0.15, sides);
    
    // Volumetric Neon Beam Glow
    float glow = 0.012 / (gateDist + 0.015);
    glow *= smoothstep(4.2, 1.5, z) * smoothstep(0.08, 0.3, z); // Fade in & out

    // Dual EDM Festival Palette
    float colorMix = 0.5 + 0.5 * sin(fi * 0.7 + timeAng + hueShift * 6.2831853);
    vec3 gateColor = mix(neonA.rgb, neonB.rgb, colorMix);

    col += gateColor * glow * bloomPower;
  }

  // High-intensity central laser beam
  float centerLaser = 0.003 / (length(uv) + 0.02);
  col += mix(neonA.rgb, vec3(1.0), 0.5) * centerLaser * (1.0 + bassKick * 2.0);

  // Edge falloff
  col = col / (1.0 + col * 0.4); // Highlight compression against whiteout
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
