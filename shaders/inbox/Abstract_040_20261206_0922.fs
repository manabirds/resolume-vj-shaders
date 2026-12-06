/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic swirling neon plasma vortex with multi-octave domain warping.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreContrast", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.8, "MAX": 2.5 },
    { "NAME": "depthPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(float t, float shift) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + shift;
  return a + b * cos(6.28318 * (c * t + d));
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float fbm(vec2 p) {
  float v = 0.0;
  float amp = 0.5;
  mat2 r = rot(0.5);
  for (int i = 0; i < 4; i++) {
    v += amp * sin(p.x) * cos(p.y);
    p = r * p * 2.05;
    amp *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  float t = TIME * speed * 0.7;

  // Vortex spiral rotation
  float spiral = angle + r * vortexTwist - t * 0.5;
  vec2 p = vec2(cos(spiral), sin(spiral)) * r * warpScale;

  // Multi-octave domain warping
  vec2 q = vec2(fbm(p + vec2(0.0, t * 0.4)), fbm(p + vec2(4.3, 1.2 - t * 0.3)));
  vec2 warp = vec2(fbm(p + complexity * q + vec2(1.7, 9.2) + t * 0.2),
                   fbm(p + complexity * q + vec2(8.3, 2.8) - t * 0.3));
  float f = fbm(p + warp * 2.0);

  // High-contrast luminous bands
  float bands = sin((f + r * 1.5 - t * 0.6) * 6.28318);
  bands = pow(abs(bands), coreContrast * 2.0);

  // 3D pseudo-shading / normal slope
  vec2 eps = vec2(0.02, 0.0);
  float fx = fbm(p + warp * 2.0 + eps.xy) - f;
  float fy = fbm(p + warp * 2.0 + eps.yx) - f;
  vec3 norm = normalize(vec3(fx, fy, 0.08));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.6));
  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);

  // Color mapping with dynamic neon palette
  float colIndex = f * 1.2 + r * 0.8 + t * 0.1;
  vec3 baseCol = palette(colIndex, hueShift);
  vec3 neonGlow = palette(colIndex + 0.35, hueShift) * 1.4;

  // Vignette & deep dark negative space
  float vignette = smoothstep(1.3, 0.2, r);
  float depth = 1.0 - smoothstep(0.0, 0.9, r * (1.0 + 0.3 * sin(t * 1.5) * depthPulse));

  // Composite lighting and radiant ribbons
  vec3 col = baseCol * bands * (0.6 + 0.6 * diff);
  col += neonGlow * pow(bands, 1.5) * glowIntensity;
  col += vec3(0.9, 0.95, 1.0) * spec * glowIntensity * bands;
  col *= vignette * (0.4 + 0.6 * depth);

  // Keep background deep, prevent over-saturation
  col = col / (1.0 + col * 0.35);

  gl_FragColor = vec4(col, 1.0);
}