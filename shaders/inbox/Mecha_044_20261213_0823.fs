/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "teethCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "plasmaPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "hazardColor", "TYPE": "color", "DEFAULT": [1.0, 0.5, 0.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float l = length(p);
  float w = sin(a * teeth) * 0.04;
  return abs(l - r + w) - 0.035;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float g1 = sdGear(uv, 0.45, teethCount, t);
  float g2 = sdGear(uv, 0.65, teethCount * 1.5, -t * 0.7);
  float core = length(uv) - 0.2;

  float dMetal = min(g1, g2);
  vec2 n = normalize(vec2(dFdx(dMetal), dFdy(dMetal)) + 0.0001);
  vec2 lightDir = normalize(vec2(cos(t * 2.0), sin(t * 2.0)));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec2(0.0, 1.0)), 0.0), 16.0) * metallic;

  float mask = 1.0 - smoothstep(0.0, 0.008, dMetal);
  vec3 metalCol = mix(vec3(0.05, 0.06, 0.08), vec3(0.5, 0.55, 0.6), diff) + spec;

  vec3 col = metalCol * mask;
  col += hazardColor.rgb * smoothstep(0.015, 0.0, abs(dMetal)) * 0.8;

  float plasma = (0.04 / (abs(core) + 0.03)) * plasmaPower * (0.8 + 0.6 * beat);
  vec3 pCol = plasmaColor.rgb;
  if (hueShift > 0.01) pCol = mix(pCol, hazardColor.rgb, hueShift);
  col += pCol * plasma;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
