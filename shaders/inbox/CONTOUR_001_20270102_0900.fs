/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic iso-elevation lines trace invisible mountain ridges from an oblique aerial viewpoint, drifting steadily through dark negative space.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise2D(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float val = 0.0;
  float amp = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    val += amp * noise2D(p);
    p = rot * p * 2.02;
    amp *= 0.5;
  }
  return val;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 timeDrift = vec2(cos(t), sin(t)) * 0.7;
  
  // Oblique 3D tilt perspective transform
  float z = 1.0 / max(1.0 - uv.y * uTilt, 0.15);
  vec2 p = vec2(uv.x * z, (uv.y - 0.2) * z) * uScale + timeDrift;
  
  float h = fbm(p);
  float midKick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + pow(clamp(audioMed, 0.0, 1.0), 2.5);
  h += midKick * 0.12 * sin(p.x * 3.0 + t);
  
  float scaledH = h * uLevels;
  float lineDist = abs(fract(scaledH) - 0.5);
  float fw = max(fwidth(scaledH), 0.0001);
  float lineEdge = smoothstep(fw * 1.5, 0.0, lineDist);
  float wideGlow = exp(-lineDist * 9.0) * 0.45;
  float totalLine = lineEdge + wideGlow;
  
  // Elevation color gradient: low=cyan, high=gold/amber
  vec3 colLow = vec3(0.0, 0.85, 1.0);
  vec3 colHigh = vec3(1.0, 0.82, 0.25);
  vec3 baseCol = mix(colLow, colHigh, smoothstep(0.3, 0.75, h));
  
  vec3 col = baseCol * totalLine * (1.0 + midKick * 1.8);
  
  // Depth fade out at top horizon
  col *= smoothstep(0.9, 0.1, uv.y * uTilt);
  
  // Anti-whiteout tonemap & black-floor cut
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
