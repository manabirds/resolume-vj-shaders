/*{
  "DESCRIPTION": "Infinite sacred geometry and glowing lotus wireframe tunnel for Layer 4 main visual loops.",
  "CREDIT": "VJ Shader Expert",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Geometry", "Tunnel"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 }
  ]
}*/

vec3 astralPalette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (t + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  uv /= max(zoom, 0.1);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float n = floor(symmetry + 0.5);
  float seg = 6.2831853 / max(n, 3.0);
  float t = TIME * speed * 0.4;

  vec3 col = vec3(0.015, 0.01, 0.035) * (1.0 - smoothstep(0.0, 1.3, r));

  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float z = fract(fi * 0.1 - t);
    float fade = smoothstep(0.0, 0.22, z) * smoothstep(1.0, 0.72, z);
    float scale = mix(6.5, 0.28, z) / max(tunnelDepth, 0.2);

    float rot = twist * (1.0 - z) * 1.8 + t * 0.5 + fi * 0.2618;
    float ang = mod(a + rot, seg) - 0.5 * seg;
    vec2 p = vec2(cos(ang), abs(sin(ang))) * (r * scale);

    float breathe = 0.12 * pulse * sin(t * 6.2831853 + z * 6.2831853);
    float poly = abs(p.x - (0.65 + breathe));
    float lotus = abs(length(p - vec2(0.45, 0.0)) - (0.34 + 0.06 * breathe));
    float spoke = abs(p.y);

    float wire = 0.014 / (poly + 0.008) + 0.011 / (lotus + 0.008) + 0.005 / (spoke + 0.012);
    vec3 layerCol = astralPalette(hueShift + z * 0.65 + fi * 0.07);
    col += layerCol * wire * fade * glowIntensity * 0.22;
  }

  float core = (0.045 / (r + 0.06)) * (0.65 + 0.35 * pulse);
  col += astralPalette(hueShift + 0.15) * core * glowIntensity * 0.42;

  col = 1.0 - exp(-col * 1.15);
  gl_FragColor = vec4(col, 1.0);
}
