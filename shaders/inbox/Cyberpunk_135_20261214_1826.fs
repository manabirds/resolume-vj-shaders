/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(p.x * 0.866025 + p.y * 0.5, p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv) + 0.001;
  float a = atan(uv.y, uv.x);

  // Perspective 3D tunnel projection
  float z = (1.0 / r) + (TIME * speed * 2.0);
  float zWrap = mod(z, 1.0);

  // Hexagonal gate distance in perspective
  vec2 pProj = (uv / r) * zWrap;
  float hex = hexDist(pProj);
  float gateLine = smoothstep(0.04, 0.0, abs(hex - 0.75));

  // Longitudinal concert laser rays
  float lasers = smoothstep(0.08, 0.0, abs(sin(a * 6.0 + tLoop * 0.5))) * smoothstep(0.1, 0.8, r);

  // Depth fading & neon volumetric glow
  float depthFade = smoothstep(0.0, 0.6, r);
  vec3 gateTint = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(z * 0.5 + tLoop));

  vec3 col = gateLine * gateTint * (1.2 + beat * 0.8) * depthFade;
  col += lasers * primaryColor.rgb * 0.7 * depthFade;
  col += exp(-r * 8.0) * accentColor.rgb * (1.0 + beat * 1.2) * glowIntensity;

  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
