/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "tunnelSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] },
    { "NAME": "goldColor", "TYPE": "color", "DEFAULT": [1.0, 0.75, 0.2, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Infinite logarithmic tunnel mapping with 8s wrap
  float z = fract(log(max(r, 0.001)) * 0.8 - loopProgress * tunnelSpeed * 2.0);
  
  // N-fold kaleidoscopic sacred mandala folding
  float symSector = 6.2831853 / symmetry;
  float modA = mod(a + t * 0.25, symSector) - symSector * 0.5;
  vec2 p = vec2(cos(modA), sin(modA)) * r;
  
  // Sacred geometric overlapping circles and star lattice
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.12 + audioBass * 0.2;
  float dCircle1 = abs(length(p - vec2(0.35 + beat, 0.0)) - 0.28);
  float dCircle2 = abs(length(p - vec2(0.65, 0.0)) - 0.24);
  float dRing = abs(r - 0.55);
  float dWire = min(min(dCircle1, dCircle2), dRing);
  
  // Infinite polygon tunnel wireframes
  float polyEdge = abs(sin(z * 6.2831853 * 4.0));
  
  float wireIntensity = (0.004 / (dWire + 0.002)) * (0.6 + beat * 0.5);
  float tunnelIntensity = (0.003 / (polyEdge + 0.01)) * (1.0 - smoothstep(0.0, 0.8, r));
  
  vec3 pCol = primaryColor.rgb;
  vec3 gCol = goldColor.rgb;
  if (hueShift > 0.01) {
    pCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + hueShift));
    gCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.33, 0.67, 0.0) + hueShift));
  }
  
  // Deep cosmic center negative space with luminous geometric highlights
  vec3 col = pCol * wireIntensity * wireGlow;
  col += gCol * tunnelIntensity * 0.45;
  
  // Central sacred star emitter
  float starCore = 0.008 / (r * r + 0.003);
  col += gCol * starCore * (0.06 + beat * 0.08);
  
  col = col / (1.0 + col * 0.22);
  gl_FragColor = vec4(col, 1.0);
}
