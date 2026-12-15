/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueBase", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;

  // Isometric coordinate transformation
  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridScale;
  vec2 f = fract(iso) - 0.5;
  vec2 id = floor(iso);

  float distOrigin = length(id) / gridScale;
  float height = sin(distOrigin * 3.0 - t) * waveHeight * (0.8 + beat);

  // Facet identification: top, left, right
  vec3 col = vec3(0.0);
  float faceShade = 0.0;
  float edgeDist = 0.0;

  if (f.x + f.y > 0.0) {
    if (f.x > f.y) {
      faceShade = 0.45; // Right face
      edgeDist = min(abs(f.y), abs(f.x - 0.5));
    } else {
      faceShade = 0.25; // Left face
      edgeDist = min(abs(f.x), abs(f.y - 0.5));
    }
  } else {
    faceShade = 0.85; // Top face
    edgeDist = min(abs(f.x + 0.5), abs(f.y + 0.5));
  }

  vec3 baseCube = mix(vec3(0.03, 0.04, 0.06), accentColor.rgb, 0.2) * faceShade;
  
  // Neon glowing facet borders
  float edgeGlow = 0.008 / (edgeDist + 0.005) * glowIntensity;
  float hue = fract(hueBase + height * 0.15 + distOrigin * 0.1);
  vec3 edgeCol = hsv(hue, 0.9, 1.0);

  col = baseCube + edgeCol * edgeGlow;
  col = col / (1.0 + col * 0.5);

  gl_FragColor = vec4(col, 1.0);
}
