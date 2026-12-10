/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "laserY", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] },
    { "NAME": "monolithColor", "TYPE": "color", "DEFAULT": [0.25, 0.27, 0.3, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5 + audioBass * 0.4;

  vec3 col = vec3(0.015, 0.015, 0.018);

  // Sliding Brutalist Heavy Monolith Columns
  float xMod = fract(uv.x * pillarCount * 0.5 + 0.5) - 0.5;
  float colId = floor(uv.x * pillarCount * 0.5);
  float slide = sin(colId * 2.0 + loopT) * 0.25;
  
  float slabDist = abs(uv.y + slide) - 0.55;
  float slabEdge = abs(xMod) - 0.38;
  float slab = max(slabDist, slabEdge);

  if (slab < 0.0) {
    vec3 norm = normalize(vec3(xMod * 2.0, uv.y + slide, 0.2));
    vec3 light = normalize(vec3(0.5, 0.8, 1.0));
    float diff = max(dot(norm, light), 0.0);
    float spec = pow(max(dot(reflect(-light, norm), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    col = monolithColor.rgb * (0.3 + 0.6 * diff) + vec3(0.9) * spec * 0.4;
  }
  
  // Industrial Wireframe Outline
  float wire = 0.006 / (abs(slab) + 0.008);
  col += vec3(0.7, 0.75, 0.8) * wire * 0.25;

  // Razor-Sharp Synchronized Club Laser Beam
  float lY = uv.y - (laserY + sin(loopT) * 0.15);
  float laser = 0.005 / (abs(lY) + 0.004);
  col += laserColor.rgb * laser * (1.2 + beat) * glowIntensity;

  // Horizontal Warning Stripe Pulse
  float stripe = step(0.5, fract((uv.y + loopProgress * 2.0) * 20.0)) * 0.15;
  if (slab < 0.0) col += laserColor.rgb * stripe * beat;

  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
