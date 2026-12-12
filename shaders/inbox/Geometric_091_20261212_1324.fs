/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Contrast Sacred Geometry Mandala for Layer 3 Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.004, "MIN": 0.001, "MAX": 0.015 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // N-fold rotational symmetry
  float sector = 6.2831853 / symmetry;
  float foldedA = abs(mod(a + tLoop * 0.25, sector) - sector * 0.5);
  vec2 p = vec2(cos(foldedA), sin(foldedA)) * r;

  // Concentric polygon & flower petal lines
  float rings = abs(sin(r * ringDensity * 3.14159 - tLoop * 2.0));
  float ringLines = smoothstep(lineThickness * 3.0, 0.0, rings);

  // Intersecting sacred circles
  vec2 cPos = p - vec2(0.35 + 0.05 * sin(tLoop), 0.0);
  float circleSDF = abs(length(cPos) - (0.25 + beat * 0.04));
  float petalLines = smoothstep(lineThickness * 2.0, 0.0, circleSDF);

  // Star polygon rays
  float star = abs(p.y - p.x * 0.57735);
  float starLines = smoothstep(lineThickness, 0.0, star) * step(0.1, r) * step(r, 0.85);

  // Outer rim flower lattice
  float outerFlower = abs(sin(a * (symmetry * 0.5) + tLoop) * 0.15 + 0.65 - r);
  float rim = smoothstep(lineThickness * 2.5, 0.0, outerFlower);

  float shape = ringLines * 0.4 + petalLines * 1.0 + starLines * 0.8 + rim * 0.9;
  vec3 col = primaryColor.rgb * shape * (1.0 + beat * 0.8);
  col += vec3(0.9, 0.4, 1.0) * petalLines * 0.7;
  col += vec3(0.2, 1.0, 0.8) * rim * 0.5;
  col *= glowIntensity;

  // Hue rotation
  float hA = hueShift * 6.2831853;
  mat2 rot = mat2(cos(hA), -sin(hA), sin(hA), cos(hA));
  col.gb = rot * col.gb;
  col = abs(col);

  // Strict Layer 3 Max-Channel Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
