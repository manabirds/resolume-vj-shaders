/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "ringColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass);
  vec3 col = vec3(0.0);

  float gear1 = abs(r - coreRadius) - 0.04 - 0.02 * sin(a * gearTeeth + t * 2.0);
  float gear2 = abs(r - (coreRadius + 0.2)) - 0.03 - 0.02 * cos(a * (gearTeeth * 0.75) - t * 2.0);
  float core = abs(r - 0.18 - beat * 0.04) - 0.015;

  vec2 lightDir = normalize(vec2(cos(t), sin(t)));
  float diffuse = clamp(dot(normalize(uv), lightDir), 0.0, 1.0);
  float spec = pow(diffuse, 16.0);

  float g1Beam = 0.007 / (max(gear1, 0.0002) + 0.006);
  float g2Beam = 0.007 / (max(gear2, 0.0002) + 0.006);
  float cBeam = 0.01 / (max(core, 0.0001) + 0.005);

  col += ringColor.rgb * (g1Beam * (0.8 + 0.4 * spec));
  col += mix(ringColor.rgb, coreColor.rgb, 0.5) * (g2Beam * (0.8 + 0.4 * spec));
  col += coreColor.rgb * cBeam * (1.2 + beat * 1.5);

  float radialBlades = abs(sin(a * 4.0 + t)) * step(coreRadius * 0.7, r) * step(r, coreRadius + 0.3);
  col += coreColor.rgb * radialBlades * 0.2 * (0.5 + 0.5 * audioMed);

  col *= glowIntensity;
  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
