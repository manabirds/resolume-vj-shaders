/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 3 Sacred Geometry Mandala Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;

  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float audioReact = (audioBass * 0.4 + audioMed * 0.2 + audioVolume * 0.2);
  float t = TIME * speed * 0.4 + (phase * 0.2) + beatPulse * 0.08;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscope folding
  float seg = 6.2831853 / floor(symmetry);
  a = mod(a, seg) - 0.5 * seg;
  a = abs(a);
  
  // Swirl & rotation
  a += sin(r * 3.5 - t * 1.5) * twist * 0.3;
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Sacred geometry concentric polygonal lattice
  float lines = 0.0;
  float beams = 0.0;

  for (float i = 1.0; i <= 4.0; i += 1.0) {
    float rad = i * (0.28 / scale) + sin(t * 0.8 + i) * 0.03 * (1.0 + audioReact);
    // Ring
    float dRing = abs(r - rad) - 0.003;
    lines += 0.0025 / (max(dRing, 0.0008) + 0.002);
    
    // Overlapping intersecting star polygons
    float starA = mod(a + i * 0.35 + t * 0.15 * (mod(i, 2.0) == 0.0 ? 1.0 : -1.0), seg);
    float pDist = abs(sin(starA * (symmetry * 0.5)) * r - 0.08 * i);
    beams += 0.002 / (pDist + 0.006);
  }

  // Radial faceted rays
  float ray = pow(abs(cos(a * symmetry * 1.5 + t * 0.5)), 12.0) * exp(-r * 2.2);
  float centralCore = 0.012 / (r + 0.04);

  // Combine elements
  float structure = (lines * 0.65 + beams * 0.5 + ray * 1.8 + centralCore * 0.6) * glowIntensity;
  structure *= (1.0 + beatPulse * 0.5 + audioReact * 0.8);

  // Palette generation
  float hue = fract(hueShift + r * 0.35 - t * 0.1);
  vec3 baseCol = hsv2rgb(vec3(hue, 0.75, 1.0));
  vec3 mixedCol = mix(coreColor.rgb, baseCol, smoothstep(0.1, 0.8, r));

  // Lighting shading & highlight compression
  vec3 col = mixedCol * structure;
  col += vec3(0.9, 0.95, 1.0) * pow(clamp(structure * 0.35, 0.0, 1.0), 3.0); // Specular center shine
  col = col / (1.0 + col * 0.6); // Soft-clamping anti-whiteout

  // High contrast vignette for seamless overlay blending
  col *= smoothstep(1.3, 0.3, r);

  // Strict Layer 3 Alpha convention (max channel)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}