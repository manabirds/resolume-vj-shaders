/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 2.5D Isometric Voxel Cube Field background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 40.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast3D", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.6, 1.0] }
  ]
}*/

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float t = TIME * speed * 0.4 + phase * 0.2;

  // Skew coordinates for Isometric Hexagonal Grid
  vec2 p = uv * gridScale;
  const mat2 iso = mat2(1.0, 0.577350269, 0.0, 1.154700538);
  vec2 pIso = iso * p;

  vec2 g1 = floor(pIso);
  vec2 f1 = fract(pIso);
  vec2 g2 = floor(pIso - 0.5);
  vec2 f2 = fract(pIso - 0.5) - 0.5;

  // Determine hex center
  vec2 hexCenter = (dot(f1 - 0.5, f1 - 0.5) < dot(f2, f2)) ? (g1 + 0.5) : (g2 + 1.0);
  mat2 invIso = mat2(1.0, -0.5, 0.0, 0.866025404);
  vec2 cellWorld = invIso * hexCenter;

  // Undulating architectural wave per voxel
  float distOrigin = length(cellWorld);
  float wave = sin(cellWorld.x * 0.35 + t * 1.5) * cos(cellWorld.y * 0.35 + t * 1.2);
  wave += 0.5 * sin(distOrigin * 0.4 - t * 2.0 + beat * 1.2);
  float height = (wave * 0.5 + 0.5) * (waveHeight + audioBass * 0.6);

  // Offset fragment by voxel height to create stepped 3D elevation
  vec2 displacedP = p - vec2(0.0, height * 0.85);
  vec2 dIso = iso * displacedP;
  vec2 df = fract(dIso) - 0.5;

  // Identify the 3 faces of the isometric cube (Top, Left, Right)
  float ang = atan(df.y, df.x);
  float faceShade = 0.25;
  float faceType = 0.0;
  
  if (ang > 0.5236 && ang < 2.6179) {
    faceShade = 0.95; // Top face (bright)
    faceType = 1.0;
  } else if (ang >= -2.6179 && ang <= -0.5236) {
    faceShade = 0.35; // Bottom left (shadow)
    faceType = 2.0;
  } else {
    faceShade = 0.58; // Bottom right (mid-tone)
    faceType = 3.0;
  }

  // Edge detection within voxel face
  vec3 s = abs(vec3(df.x * 1.7320508 + df.y, -df.x * 1.7320508 + df.y, -df.y * 2.0));
  float edgeDist = 1.0 - max(max(s.x, s.y), s.z);
  float edge = smoothstep(0.08, 0.01, edgeDist);
  float innerEdge = smoothstep(0.05, 0.0, min(abs(df.y - df.x * 0.57735), abs(df.y + df.x * 0.57735)));
  edge = clamp(edge + innerEdge * 0.8, 0.0, 1.0);

  // Dynamic colors: Cyan, Magenta, Amber palette
  vec3 hsvBase = rgb2hsv(edgeColor.rgb);
  hsvBase.x = fract(hsvBase.x + hueShift + wave * 0.25 + audioMed * 0.1);
  vec3 dynEdgeCol = hsv2rgb(hsvBase);

  vec3 hsvAcc = rgb2hsv(accentColor.rgb);
  hsvAcc.x = fract(hsvAcc.x + hueShift);
  vec3 dynAccCol = hsv2rgb(hsvAcc);

  vec3 finalEdgeCol = mix(dynEdgeCol, dynAccCol, clamp(height * 0.6, 0.0, 1.0));

  // Shaded matte faces on black base
  vec3 faceCol = mix(vec3(0.02, 0.03, 0.05), finalEdgeCol * 0.15, faceShade * contrast3D);
  faceCol *= (0.4 + 0.6 * faceShade);

  // Subtle center vignetting for background hierarchy
  float vignette = smoothstep(1.3, 0.2, length(uv));

  // Composite edges and dark 3D cube body
  vec3 col = faceCol + finalEdgeCol * edge * edgeGlow * (1.0 + 0.5 * beat);
  col *= vignette;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}