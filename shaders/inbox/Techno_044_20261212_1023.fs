/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "columnCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "laserCutGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.1, 1.0] },
    { "NAME": "steelColor", "TYPE": "color", "DEFAULT": [0.65, 0.75, 0.85, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.7 + 0.3);

  vec2 p = uv;
  float nCols = floor(columnCount);
  float colW = 1.8 / nCols;
  float colID = floor((p.x + 0.9) / colW);
  float colX = mod(p.x + 0.9, colW) - colW * 0.5;

  float slide = sin(colID * 1.57 + tLoop * 2.0) * 0.35 * (1.0 + beat * 0.4);
  float pillarY = p.y + slide;

  // Monolith SDF
  vec2 bSize = vec2(colW * 0.42, 0.65);
  vec2 dPillar = abs(vec2(colX, pillarY)) - bSize;
  float d = length(max(dPillar, 0.0)) + min(max(dPillar.x, dPillar.y), 0.0);

  vec3 col = vec3(0.0);
  if (d < 0.0) {
    vec2 light = vec2(cos(tLoop), sin(tLoop)) * 0.7;
    float diffuse = clamp(dot(normalize(light - uv), vec2(0.707)), 0.1, 1.0);
    float spec = pow(max(1.0 - length(uv - light), 0.0), 3.0) * metalReflect;
    float brushed = sin(pillarY * 120.0) * 0.08;
    col = steelColor.rgb * (diffuse * 0.4 + brushed) + vec3(1.0) * spec;
  }

  // Laser seam glowing lines
  float laserSeam = (0.007 * laserCutGlow) / (abs(d) + 0.008);
  vec3 laserCol = mix(accentColor.rgb, vec3(0.0, 0.8, 1.0), hueShift);
  col += laserCol * laserSeam * (1.0 + beat * 0.8);

  // Horizontal security scan laser
  float scanY = abs(uv.y - sin(tLoop * 2.0) * 0.55);
  float scanLine = (0.003 * laserCutGlow) / (scanY + 0.005);
  col += laserCol * scanLine * 0.75;

  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
