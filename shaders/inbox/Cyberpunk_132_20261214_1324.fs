/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "laserWidth", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float loopProg = fract(TIME * speed / 8.0);
  float camZ = loopProg * gateRepeat * 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 col = vec3(0.0);
  
  // Fast 2.5D perspective gate layers rushing towards camera
  for (int i = 1; i <= 12; i++) {
    float fi = float(i);
    float z = mod(fi * gateRepeat - camZ, 6.0) + 0.15;
    float pScale = 1.0 / z;
    vec2 p = uv * (1.6 * z);
    
    // Rotate tunnel gates seamlessly
    float angle = sin(loopProg * 6.2831853 + fi * 0.4) * 0.3;
    float ca = cos(angle), sa = sin(angle);
    p = vec2(p.x * ca - p.y * sa, p.x * sa + p.y * ca);
    
    float dHex = abs(sdHexagon(p, 0.85 + beat * 0.15));
    float beam = (laserWidth / (dHex + laserWidth * 0.7)) * pScale * 0.25;
    
    vec3 cGate = mix(neonCyan.rgb, neonMagenta.rgb, fract(fi * 0.25 + hueShift + loopProg));
    col += cGate * beam * glowIntensity;
  }
  
  // Symmetrical volumetric laser fans from center
  vec2 suv = vec2(abs(uv.x), uv.y);
  float laserD1 = abs(suv.y - suv.x * 0.577);
  float laserD2 = abs(suv.y - suv.x * 1.732);
  float lasers = 0.008 / (laserD1 + 0.008) + 0.008 / (laserD2 + 0.008);
  col += mix(neonMagenta.rgb, neonCyan.rgb, 0.5 + 0.5 * sin(loopProg * 6.2831853)) * lasers * (0.4 + audioHigh * 0.8);
  
  // Center gate depth darkener
  col *= smoothstep(0.02, 0.25, r);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
