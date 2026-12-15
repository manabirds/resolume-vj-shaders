/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Neon Hex Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), p.x * 0.8660254 + p.y * 0.5);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.8 + 0.5 * audioBass);

  float r = length(uv) + 0.0001;
  float z = (tunnelFov / r);
  
  // Seamless travel loop in Z
  float loopZ = mod(TIME * speed * 2.0, 8.0);
  float zTravel = z - loopZ;

  // Angular coordinate with twist
  float a = atan(uv.y, uv.x) + sin(z * 0.2 + TIME * speed * 0.5) * twistAmount;
  vec2 hexCoord = vec2(cos(a), sin(a)) * r;

  vec3 finalCol = vec3(0.0);
  float currentGateZ = floor(zTravel / gateRepeat) * gateRepeat;

  // Render 6 perspective gate slices with glowing edges
  for (int i = 0; i < 7; i++) {
    float gateDepth = currentGateZ + float(i) * gateRepeat;
    if (gateDepth < 0.2) continue;
    
    float scaleAtZ = tunnelFov / gateDepth;
    vec2 pAtGate = uv / scaleAtZ;
    
    // Rotate alternate gates for visual energy
    float rot = sin(gateDepth * 0.4) * 0.5;
    float cr = cos(rot), sr = sin(rot);
    pAtGate = mat2(cr, -sr, sr, cr) * pAtGate;

    float d = abs(hexDist(pAtGate) - 1.0);
    float edgeGlow = (glowWidth * (1.0 + beatPulse * 0.4)) / (d + 0.015);
    float depthFade = clamp(1.0 / (1.0 + gateDepth * 0.15), 0.0, 1.0);

    // Complementary EDM Palette: Electric Cyan and Hot Magenta
    float colorPick = fract(gateDepth * 0.18 + hueShift);
    vec3 gateColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.05, 0.65), step(0.5, colorPick));
    finalCol += gateColor * pow(edgeGlow, 1.35) * depthFade;
  }

  // Central high-speed EDM spotlight ray
  float centerRay = 0.015 / (r + 0.01) * (1.0 + beatPulse * 0.8);
  vec3 rayCol = hsv2rgb(vec3(fract(0.85 + hueShift), 0.8, 1.0));
  finalCol += rayCol * centerRay * glowIntensity;

  // Contrast curve
  finalCol = finalCol / (1.0 + finalCol * 0.45);
  gl_FragColor = vec4(finalCol, 1.0);
}
