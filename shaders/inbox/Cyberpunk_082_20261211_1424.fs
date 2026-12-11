/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bloomIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.95, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagon(in vec2 p, in float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float beatSurge = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  vec3 col = vec3(0.0);
  float numGates = gateDensity;
  
  // Seamless Perspective 3D Neon Gate Tunnel (Camera flies forward seamlessly)
  for (int i = 0; i < 16; i++) {
    float fi = float(i);
    if (fi >= numGates) break;
    
    float zOffset = fract(fi / numGates - tLoop);
    float z = zOffset * 4.0 + 0.15;
    float pScale = 1.0 / z;
    
    // Twist rotation along tunnel
    float rot = (1.0 - zOffset) * 3.14159265 * tunnelTwist;
    mat2 rotM = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 gateP = rotM * uv * pScale;

    float dHex = abs(sdHexagon(gateP, 0.75)) - 0.02;
    float gateFade = smoothstep(0.0, 0.35, zOffset) * smoothstep(1.0, 0.7, zOffset);
    float glow = 0.007 / (abs(dHex) + 0.008) * gateFade * bloomIntensity;
    
    vec3 gateColor = mix(neonCyan.rgb, neonMagenta.rgb, fract(fi * 0.35));
    col += gateColor * glow * (1.0 + beatSurge * 0.8);
  }

  // Symmetric concert laser fans in X-formation
  vec2 laserUV = abs(uv);
  float laserBeam = abs(laserUV.y - laserUV.x * 0.58);
  col += neonMagenta.rgb * (0.003 / (laserBeam + 0.006)) * (0.7 + beatSurge * 1.2);

  // Subtle central horizon beacon
  col += neonCyan.rgb * (0.005 / (length(uv) + 0.02)) * (0.8 + beatSurge);

  gl_FragColor = vec4(col, 1.0);
}
