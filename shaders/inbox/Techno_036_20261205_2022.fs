/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Industrial Brutalist Blast Gate Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateSpread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "metalSpecular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightOrbitSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec2 p, float t) {
  vec2 ap = abs(p);
  float gateMotion = sin(t * 1.5) * 0.25 * gateSpread;
  
  // Heavy interlocking blast gate slabs
  vec2 gp = ap - vec2(0.55 + gateMotion, 0.0);
  float box1 = max(gp.x - 0.35, abs(gp.y) - 0.75);
  
  // Horizontal hydraulic bar trusses
  float barY = mod(ap.y + 0.1, 0.25) - 0.125;
  float bars = max(max(abs(barY) - 0.035, ap.x - 0.9), 0.25 - ap.x);
  
  // Central blast aperture frame (octagonal rim)
  float oct = max((ap.x + ap.y) * 0.7071 - 0.45, max(ap.x - 0.4, ap.y - 0.4));
  float octHole = max((ap.x + ap.y) * 0.7071 - 0.38, max(ap.x - 0.33, ap.y - 0.33));
  float ring = max(oct, -octHole);

  // Diagonal bracing cuts
  float diagCut = abs((ap.x - ap.y) * 0.7071) - 0.04;
  box1 = max(box1, -diagCut);

  return min(min(box1, bars), ring);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  // 2.5D Surface Height and SDF Evaluation
  float d = map(uv, t);
  
  // Clean pure black negative space isolation for Add/Screen layering
  if (d > 0.08) {
    gl_FragColor = vec4(0.0);
    return;
  }

  // Numerical normal estimation for 2.5D lighting
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    map(uv + eps.xy, t) - map(uv - eps.xy, t),
    map(uv + eps.yx, t) - map(uv - eps.yx, t),
    0.04
  ));

  // Orbiting industrial point light
  float lt = TIME * lightOrbitSpeed;
  vec3 lightPos = vec3(sin(lt) * 0.7, cos(lt * 0.8) * 0.5, 0.35);
  vec3 pos = vec3(uv, 0.0);
  vec3 lightDir = normalize(lightPos - pos);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);

  // Gunmetal Diffuse & Anisotropic-feel Specular
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, halfDir), 0.0), 32.0) * metalSpecular;
  
  // Dark cold brutalist base material
  vec3 gunmetal = vec3(0.08, 0.09, 0.11) + vec3(0.25, 0.28, 0.32) * diff + vec3(0.9, 0.95, 1.0) * spec;

  // Sharp laser/electric accent edges and circuit grooves
  float edge = 1.0 - smoothstep(0.0, 0.018, abs(d));
  float pulse = (0.7 + 0.3 * sin(t * 3.0 + length(uv) * gridDensity * 2.0)) * corePulse;
  
  // Vivid high-contrast neon accents (Laser Cyan/Orange toggle via hueShift)
  vec3 neonBase = hsv2rgb(vec3(fract(0.52 + hueShift), 0.95, 1.0));
  vec3 accentLight = neonBase * edge * (2.2 * neonGlow + pulse);

  // Structural grid etching in background structure
  vec2 gridUV = fract(uv * gridDensity) - 0.5;
  float gridLine = 1.0 - smoothstep(0.0, 0.05, abs(gridUV.x) * abs(gridUV.y));
  gunmetal += vec3(0.04, 0.05, 0.06) * gridLine;

  // Composite Foreground Structures
  float mask = smoothstep(0.015, -0.005, d);
  vec3 col = gunmetal * mask + accentLight;

  // Anti-whiteout soft compression
  col = col / (1.0 + col * 0.25);

  // Robust Layer 3 Alpha for Add/Screen compositing in Resolume
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}