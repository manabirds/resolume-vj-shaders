/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "geometryTwist", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "paletteCycle", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Rotary fold symmetry
  float sector = 6.2831853 / symmetryFold;
  a = mod(a + tCycle * 0.2, sector) - 0.5 * sector;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Recursive sacred nested rings & polygons
  float accum = 0.0;
  for(float i = 1.0; i <= 6.0; i += 1.0) {
    float rad = i / ringDensity + sin(i * 1.5 + tCycle) * 0.04;
    float ringDist = abs(r - rad);
    
    // Cross star facets inside folded coordinate
    vec2 rotP = p;
    float angleOffset = i * geometryTwist + tCycle * 0.3;
    rotP = mat2(cos(angleOffset), -sin(angleOffset), sin(angleOffset), cos(angleOffset)) * rotP;
    float starDist = abs(rotP.x) * abs(rotP.y);

    float line1 = 0.003 / (ringDist + 0.005);
    float line2 = 0.001 / (starDist + 0.002);
    accum += (line1 * 0.6 + line2 * 0.4) * (1.0 / i);
  }

  accum *= (1.0 + beat * 0.6);
  vec3 col = primaryColor.rgb * accum * glowIntensity;
  vec3 goldTint = vec3(1.0, 0.75, 0.3) * accum * 0.6;
  col = mix(col, goldTint, sin(tCycle + r * 5.0) * 0.5 + 0.5);

  // Suppress central singularity
  col *= smoothstep(0.04, 0.12, r);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
