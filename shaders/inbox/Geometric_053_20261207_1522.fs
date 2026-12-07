/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred geometric wireframe mandala tunnel for Layer 3 overlay.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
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
  float audioKick = audioBass * 0.4 + audioVolume * 0.2;
  float t = TIME * speed * 0.4 + phase * 0.2;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscope Folding
  float seg = 6.2831853 / floor(symmetry);
  a = mod(a + 3.14159265, seg) - 0.5 * seg;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Rotate & Twist
  float ang = t * 0.5 + r * twist - beatPulse * 0.2;
  mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
  p = rot * p;

  vec3 col = vec3(0.0);
  float numLayers = floor(complexity);

  // Sacred geometric overlapping concentric layers
  for (float i = 1.0; i <= 8.0; i += 1.0) {
    if (i > numLayers) break;
    float radius = (i * 0.11) * (1.0 + audioKick * 0.3) + sin(t * 1.5 + i) * 0.02;
    
    // Regular polygon / star wireframe SDF
    float polyAngle = 6.2831853 / (3.0 + i);
    float pa = mod(atan(p.y, p.x), polyAngle) - 0.5 * polyAngle;
    float dPoly = abs(cos(pa) * length(p) - radius);
    
    // Inner concentric ring
    float dRing = abs(length(p) - radius * 0.85);
    float d = min(dPoly, dRing);

    // Dynamic sharp glow line
    float thickness = 0.003 + (beatPulse + audioHigh) * 0.003;
    float glow = (thickness / (d + thickness * 1.5)) * glowIntensity;

    // Color cycling per layer with base primaryColor blending
    float hue = fract(hueShift + i * 0.12 + t * 0.1);
    vec3 layerCol = mix(primaryColor.rgb, hsv2rgb(vec3(hue, 0.85, 1.0)), 0.6);
    col += layerCol * glow * (0.6 / i + 0.4);
  }

  // Center core energy sparkle
  float core = 0.008 / (r + 0.015) * (0.8 + beatPulse * 0.6 + audioKick);
  vec3 coreCol = mix(primaryColor.rgb, vec3(1.0), 0.5);
  col += coreCol * core * glowIntensity;

  // Tone-mapping to prevent harsh blowout while keeping rich contrast
  col = col / (1.0 + col * 0.4);

  // Vignette to guarantee absolute black edges for clean overlay
  col *= smoothstep(1.3, 0.4, r);

  // Strict Layer 3 overlay alpha calculation (max RGB channel boosted)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}