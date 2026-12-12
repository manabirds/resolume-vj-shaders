/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Architectural Steel Gates for Layer 3 Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "trussRepeat", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "laserBrightness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Mirror symmetry across vertical axis
  vec2 p = vec2(abs(uv.x), uv.y);

  // Rhythmic sliding brutalist slab gates
  float slide = gateOpening + 0.08 * sin(tLoop * 2.0) + beat * 0.05;
  float gateSDF = p.x - slide;
  float gateMask = smoothstep(0.005, -0.005, gateSDF);

  // Industrial diagonal truss lattice & grooves
  float diag1 = abs(fract((p.x + p.y) * trussRepeat) - 0.5);
  float diag2 = abs(fract((p.x - p.y) * trussRepeat) - 0.5);
  float truss = min(diag1, diag2);
  float trussLines = smoothstep(0.08, 0.0, truss) * gateMask;

  // Brushed metal 2.5D specular highlighting
  vec3 lPos = vec3(0.5 * sin(tLoop), 0.5 * cos(tLoop), 0.5);
  vec3 n = vec3(0.0, 0.0, 1.0);
  n.x = (gateSDF < 0.02 && gateSDF > -0.02) ? 0.707 : 0.0;
  float spec = pow(max(dot(n, normalize(lPos - vec3(p, 0.0))), 0.0), 8.0);
  vec3 metalCol = vec3(0.15, 0.17, 0.20) * (1.0 + spec * 1.8) + trussLines * 0.12;

  // High-energy central hazard laser / beam
  float laserSDF = abs(uv.x) - (0.005 + beat * 0.008);
  float laserGlow = 0.015 / (abs(laserSDF) + 0.015) * laserBrightness;
  vec3 laserCol = accentColor.rgb * laserGlow;

  // Industrial warning notches along gate lips
  float notch = step(0.5, fract(uv.y * 16.0)) * smoothstep(0.02, 0.0, abs(p.x - slide));
  vec3 notchCol = vec3(1.0, 0.7, 0.0) * notch * 1.2;

  vec3 col = metalCol * gateMask + laserCol + notchCol;

  // Hue shift
  float hA = hueShift * 6.2831853;
  mat2 rot = mat2(cos(hA), -sin(hA), sin(hA), cos(hA));
  col.rb = rot * col.rb;
  col = abs(col);

  // Strict Layer 3 Max-Channel Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
