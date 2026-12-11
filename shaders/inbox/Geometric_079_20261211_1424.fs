/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "fractalIter", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "mandalaColor1", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "mandalaColor2", "TYPE": "color", "DEFAULT": [0.95, 0.75, 0.1, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatSpin = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + 0.5 * audioBass);

  // Sacred Angular Symmetry folding
  float r = length(uv);
  float a = atan(uv.y, uv.x) + tLoop * 0.25 + beatSpin * 0.15;
  float symSeg = 6.2831853 / max(4.0, floor(symmetry));
  a = abs(mod(a, symSeg) - symSeg * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);
  float totalWeight = 0.0;
  float iterLimit = floor(fractalIter);

  // Inversive Fractal Mandala Folding
  for (int i = 0; i < 6; i++) {
    if (float(i) >= iterLimit) break;
    
    p = abs(p) - 0.18;
    float rotI = 0.52359877 + tLoop * 0.1;
    mat2 rotM = mat2(cos(rotI), -sin(rotI), sin(rotI), cos(rotI));
    p = rotM * p;
    p *= 1.35;
    
    // Concentric ring & star facets
    float dCirc = abs(length(p) - 0.25);
    float dPoly = abs(max(abs(p.x), abs(p.y)) - 0.15);
    float d = min(dCirc, dPoly);
    
    float lineGlow = 0.005 / (d + 0.007) * glowWidth;
    vec3 iterCol = mix(mandalaColor1.rgb, mandalaColor2.rgb, float(i) / iterLimit);
    col += iterCol * lineGlow;
  }

  // Central sacred circle glow & edge falloff
  float centerEye = 0.004 / (abs(r - 0.08) + 0.008);
  col += mandalaColor1.rgb * centerEye * 0.8;
  col *= smoothstep(0.95, 0.45, r);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
