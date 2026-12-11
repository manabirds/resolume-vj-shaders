/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "monolithBevel", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.8, "MAX": 2.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.2, 1.0] }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 p = uv;
  p.x = abs(p.x); // Bilateral symmetry
  
  // Sliding brutalist steel blast plates
  float slide = sin(t) * 0.15 + gateOpening * 0.4 + beat * 0.08;
  vec2 slabPos = p - vec2(0.45 + slide, 0.0);
  float slab = boxSDF(slabPos, vec2(0.35, 0.75));
  
  // Architectural Truss cutouts
  float cutout = abs(sin(p.y * 12.0)) - 0.25;
  slab = max(slab, -cutout);
  
  // 2.5D Brushed steel lighting
  vec2 eps = vec2(0.004, 0.0);
  float dX = boxSDF(slabPos + eps.xy, vec2(0.35, 0.75)) - boxSDF(slabPos - eps.xy, vec2(0.35, 0.75));
  float dY = boxSDF(slabPos + eps.yx, vec2(0.35, 0.75)) - boxSDF(slabPos - eps.yx, vec2(0.35, 0.75));
  vec3 N = normalize(vec3(dX, dY, monolithBevel));
  vec3 L = normalize(vec3(-0.5, 0.6, 0.8));
  vec3 H = normalize(L + vec3(0.0, 0.0, 1.0));
  
  float diff = max(dot(N, L), 0.08);
  float spec = pow(max(dot(N, H), 0.0), 24.0) * 1.5;
  
  // Gunmetal body
  vec3 steelCol = vec3(0.18, 0.2, 0.22) * diff + vec3(0.7, 0.75, 0.8) * spec;
  float slabMask = smoothstep(0.005, 0.0, slab);
  
  // Central high-energy vertical laser seam
  float laserCore = 0.005 / (abs(uv.x) + 0.004);
  float laserH = 0.003 / (abs(uv.y) + 0.008);
  vec3 laser = laserColor.rgb * (laserCore * 0.8 + laserH * 0.3) * laserIntensity * (1.0 + beat * 1.2);
  
  // Industrial warning edge-glow
  float rim = smoothstep(0.02, 0.0, abs(slab)) * 0.8;
  
  vec3 col = steelCol * slabMask + laser + laserColor.rgb * rim * 0.4;
  col = pow(col, vec3(contrast));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
