/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "petals", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "nestedRings", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.0);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float sector = 6.2831853 / floor(petals + 0.5);
  float foldAngle = mod(a + t * 0.2 + r * twist, sector) - 0.5 * sector;
  vec2 fUv = vec2(cos(foldAngle), sin(foldAngle)) * r;

  float rings = sin(r * nestedRings * 6.2831853 - t * 4.0);
  float rayLines = sin(foldAngle * (petals * 2.0));
  float geomPattern = abs(rings * rayLines) - 0.12;
  float beam = exp(-abs(geomPattern) * 20.0);

  float centralCore = exp(-r * 8.0) * (1.5 + high * 2.0);
  vec3 colBase = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.8, 0.2), hueShift);
  vec3 col = colBase * beam * lineGlow + vec3(1.0, 0.9, 0.6) * centralCore;

  col *= smoothstep(0.9, 0.7, r);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
