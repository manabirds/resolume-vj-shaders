/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Mandala Fractal Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "mandalaScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.018, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.7 + 0.5 * audioBass);

  float r = length(uv);
  if (r > 0.85) {
    gl_FragColor = vec4(0.0);
    return;
  }

  // N-fold rotational symmetry folding
  float a = atan(uv.y, uv.x) + loopAngle * 0.15;
  float sector = 6.2831853 / symmetry;
  a = abs(mod(a, sector) - sector * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r * mandalaScale;

  // Nested fractal folding steps
  float accum = 0.0;
  for (int i = 0; i < 4; i++) {
    p = abs(p) - 0.22 * float(i + 1);
    float rot = 0.785398 + sin(loopAngle + float(i)) * 0.2;
    float cr = cos(rot), sr = sin(rot);
    p = mat2(cr, -sr, sr, cr) * p;
    
    // Concentric geometric wire rings
    float ringDist = abs(length(p) - 0.25 * float(i));
    accum += (wireWidth * (1.0 + beatPulse * 0.5)) / (ringDist + 0.008);
  }

  // Outermost boundary ring
  float outerRing = abs(r - 0.52);
  accum += (wireWidth * 0.8) / (outerRing + 0.008);

  // Golden Sacred Gem Color Palette
  vec3 mandColor = hsv2rgb(vec3(fract(0.12 + hueShift + r * 0.4), 0.85, 1.0));
  vec3 col = mandColor * pow(accum, 1.2) * glowIntensity;
  col *= smoothstep(0.85, 0.7, r); // Clean edge fade
  col = col / (1.0 + col * 0.35);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
