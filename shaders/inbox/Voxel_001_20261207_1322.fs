/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "edgeWidth", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor1", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "neonColor2", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;

  // Subtle camera drift and beat bump
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float t = TIME * speed * 0.8;
  
  // 2.5D Isometric coordinate skewing
  // Convert 2D screen UV into an isometric planar tile space
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * 0.5;
  iso *= gridScale;

  // Shift grid by time along diagonal axis
  iso += vec2(t * 1.5, t * 0.75);

  // Grid cell identification
  vec2 cellId = floor(iso);
  vec2 f = fract(iso);

  // Hexagonal/isometric sub-triangle & face resolution
  // In isometric projection, each square cell in skewed space splits into 2 triangles,
  // but 3 faces meet at hexagonal centers. Analytical cube surface detection:
  vec2 p = f - 0.5;
  float dTop = max(abs(p.x + p.y), abs(p.x - p.y));
  
  // Procedural wave elevation per cube cell
  vec2 cPos = cellId * 0.2;
  float wave = sin(cPos.x + t * 2.0) * cos(cPos.y + t * 1.5);
  wave += sin(length(cPos - vec2(sin(t * 0.5), cos(t * 0.5)) * 2.0) * 2.5 - t * 3.0) * 0.5;
  wave *= waveHeight * (1.0 + 0.3 * beatPulse + 0.4 * audioMed);

  // Cube Face Partition (Top, Left, Right)
  // Using local 2D angles from cell center to approximate 3 faces of an isometric block
  float angle = atan(p.y, p.x);
  float faceId = 0.0; // 0 = Top, 1 = Left, 2 = Right
  if (p.y > 0.0 && abs(p.x) * 1.732 < p.y) {
    faceId = 0.0;
  } else if (p.x < 0.0) {
    faceId = 1.0;
  } else {
    faceId = 2.0;
  }

  // Shading per face (dark architectural matte)
  float faceShade = 0.08;
  if (faceId == 0.0) faceShade = 0.28; // Top face catches sky light
  else if (faceId == 2.0) faceShade = 0.16; // Right face medium shadow
  else faceShade = 0.07; // Left face deep shadow

  // Edge detection inside the hex/cube cell
  float distToCenterEdge = min(abs(p.x), min(abs(p.y), abs(p.x + p.y)));
  float edgeBoundary = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float edgeDist = min(distToCenterEdge, edgeBoundary);
  float edge = 1.0 - smoothstep(0.0, edgeWidth, edgeDist);

  // Edge glow & highlights
  float glow = exp(-edgeDist * 18.0) * glowIntensity;

  // Height tinting: higher cubes shift between primary & secondary neon
  float heightFactor = clamp(wave * 0.5 + 0.5, 0.0, 1.0);
  vec3 neonBase = mix(neonColor1.rgb, neonColor2.rgb, heightFactor);
  
  // Add global hueShift
  neonBase = hsv2rgb(vec3(fract(hueShift + heightFactor * 0.4 + t * 0.05), 0.85, 1.0));

  // Combine face matte color and luminous sharp wireframes
  vec3 col = neonBase * (faceShade * (0.3 + 0.7 * heightFactor));
  col += neonBase * edge * 2.2 * glowIntensity;
  col += neonBase * glow * (0.8 + 0.6 * beatPulse);

  // Center focal vignette & depth fog falloff towards corners
  float vig = smoothstep(1.4, 0.2, length(uv));
  col *= vig;

  // Compression to avoid harsh whiteout while retaining neon pop
  col = col / (1.0 + col * 0.5);

  gl_FragColor = vec4(col, 1.0);
}