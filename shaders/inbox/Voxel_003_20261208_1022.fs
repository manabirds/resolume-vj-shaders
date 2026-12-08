/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 40.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeThickness", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.2 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.5, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  // Subtle camera tilt / audio beat response
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.3);
  float t = TIME * speed * 0.8;

  // Hexagonal grid basis vectors for isometric projection
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  
  // Coordinate space transformed for isometric voxel tracking
  vec2 p = uv * gridScale;
  p.y += t * 2.0; // Steady forward flow

  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = p - gv;

  // Undulating architectural wave height calculation per cell
  float distFromCenter = length(id * 0.1);
  float wave = sin(id.x * 0.4 + t * 2.0) * cos(id.y * 0.3 + t * 1.5);
  wave += sin(distFromCenter * 3.0 - t * 3.0) * 0.5;
  wave += beat * 0.5;
  float height = (wave * 0.5 + 0.5) * waveHeight;

  // Cube facet mapping (Top, Left, Right) from hexagon polar coordinates
  float angle = atan(gv.y, gv.x);
  float sect = floor((angle + 3.14159265) / (3.14159265 / 3.0));
  
  // Directional shading values for matte faces
  float shade = 0.15; // default dark/shadow
  vec3 faceNormal = vec3(0.0);
  if (sect == 1.0 || sect == 2.0) {
    shade = 0.55; // Top face
    faceNormal = vec3(0.0, 1.0, 0.3);
  } else if (sect == 0.0 || sect == 5.0) {
    shade = 0.35; // Right face
    faceNormal = vec3(0.8, -0.2, 0.2);
  } else {
    shade = 0.20; // Left face
    faceNormal = vec3(-0.8, -0.2, 0.2);
  }

  // Sharp neon cube edges: radial spokes + outer hexagon rim
  float rEdge = abs(sin(angle * 3.0));
  float hexDist = max(abs(gv.x) * 1.7320508 + abs(gv.y), abs(gv.y) * 2.0) * 0.5;
  float rim = smoothstep(0.48 - edgeThickness, 0.5, hexDist) - smoothstep(0.5, 0.52, hexDist);
  float spokes = smoothstep(edgeThickness * 1.2, 0.0, rEdge * length(gv));
  float edge = clamp(rim + spokes * 1.2, 0.0, 1.0);

  // Dynamic neon palette with user hueShift & primary/secondary blend
  float mixFactor = clamp(0.5 + 0.5 * sin(id.x * 0.2 + id.y * 0.2 + hueShift * 6.283), 0.0, 1.0);
  vec3 neonCol = mix(primaryColor.rgb, secondaryColor.rgb, mixFactor);
  neonCol = hsv2rgb(vec3(fract(hueShift + mixFactor * 0.4 + height * 0.15), 0.85, 1.0));

  // Matte ambient face lighting
  vec3 col = neonCol * shade * (0.3 + height * 0.4);
  
  // Glowing neon edge overlay + audio reaction
  float glow = edge * edgeGlow * (1.0 + audioHigh * 0.8 + beat * 0.5);
  col += neonCol * glow * 1.6;

  // Subtle depth vignette from screen center to maintain clean background
  float vig = smoothstep(1.5, 0.2, length(uv));
  col *= 0.4 + 0.6 * vig;
  
  // Soft highlight compression for clean HDR/glare prevention
  col = col / (1.0 + col * 0.35);

  // Layer 2 background visual: Alpha is strictly 1.0
  gl_FragColor = vec4(col, 1.0);
}