/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "reactorColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "hazardColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase) * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float gearRot1 = a + t;
  float gear1 = 0.55 + 0.04 * sin(gearRot1 * gearTeeth);
  float edge1 = abs(r - gear1);

  float gearRot2 = a - t * 1.5;
  float gear2 = 0.38 + 0.03 * sin(gearRot2 * (gearTeeth * 0.75));
  float edge2 = abs(r - gear2);

  vec2 lightPos = vec2(cos(t) * 0.4, sin(t) * 0.4);
  vec3 N = normalize(vec3(uv, 0.2));
  vec3 L = normalize(vec3(lightPos - uv, 0.5));
  float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);

  vec3 col = vec3(0.0);
  float g1Beam = 0.003 / (edge1 + 0.003);
  float g2Beam = 0.003 / (edge2 + 0.003);
  col += hazardColor.rgb * g1Beam * glowIntensity;
  col += reactorColor.rgb * g2Beam * glowIntensity;

  float blades = abs(sin(a * 6.0 + t * 3.0));
  if (r > coreRadius && r < 0.35) {
    col += reactorColor.rgb * smoothstep(0.7, 0.99, blades) * (1.0 + audioBass * 0.8);
  }

  float coreGlow = (coreRadius * 0.04) / (abs(r - coreRadius) + 0.02);
  float pulse = 0.8 + 0.4 * cos(t * 2.0) + audioBass * 0.5;
  col += reactorColor.rgb * coreGlow * pulse * glowIntensity;
  col += vec3(spec * 0.6);

  float crosshairs = min(abs(uv.x), abs(uv.y));
  if (r < 0.65) col += reactorColor.rgb * (0.001 / (crosshairs + 0.002)) * 0.4;

  col = col / (1.0 + col * 0.5);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
