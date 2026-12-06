/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-impact EDM festival neon hexagon hyperdrive tunnel with thick volumetric glow.",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.45, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.7, "MAX": 1.8 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  float t = TIME * speed * 2.0;
  float pulse = 1.0 + 0.15 * sin(TIME * pulseRate * 6.28318);
  
  // 3D perspective setup
  vec3 ro = vec3(0.0, 0.0, -t);
  vec3 rd = normalize(vec3(uv, 0.75));
  
  vec3 col = vec3(0.0);
  float maxDist = 28.0;
  float stepSize = 0.65 / max(gateDensity, 0.2);
  
  // March through quantized gate layers
  for (int i = 0; i < 28; i++) {
    float zDist = float(i) * stepSize + 0.8;
    vec3 p = ro + rd * zDist;
    
    // Twist tunnel space along depth
    float rotAng = p.z * tunnelTwist * 0.18 + t * 0.1;
    float cR = cos(rotAng), sR = sin(rotAng);
    mat2 rotM = mat2(cR, -sR, sR, cR);
    vec2 pRot = rotM * p.xy;
    
    // Hexagonal gate distance
    float hexScale = coreRadius * pulse;
    float dHex = abs(sdHexagon(pRot, hexScale)) - 0.035;
    
    // Volumetric glow attenuation
    float depthFade = exp(-0.09 * zDist);
    float gateGlow = (0.018 / (max(dHex, 0.002) + 0.025)) * depthFade;
    
    // Gate neon color
    float hue = fract(hueShift + 0.55 + p.z * 0.035);
    vec3 gateCol = hsv2rgb(vec3(hue, 0.85, 1.0));
    
    col += gateCol * gateGlow * glowIntensity;
  }
  
  // Corner Laser Streamers (EDM V-Shape / X-Wing flair)
  vec2 symUv = abs(uv);
  float angleVal = atan(symUv.y, symUv.x);
  float beamDist1 = abs(symUv.y - symUv.x * 0.58);
  float beamDist2 = abs(symUv.y - symUv.x * 1.73);
  float beam = (0.005 / (beamDist1 + 0.02)) + (0.004 / (beamDist2 + 0.025));
  
  float beamFade = smoothstep(0.08, 0.7, length(uv));
  vec3 laserCol = hsv2rgb(vec3(fract(hueShift + 0.9), 0.95, 1.0));
  col += laserCol * beam * beamFade * laserBeams * glowIntensity;
  
  // Dark central depth pocket and deep space falloff
  col *= smoothstep(0.04, 0.35, length(uv));
  
  // Tonemapping to prevent clipping while staying ultra-punchy
  col = col / (1.0 + col * 0.65);
  col = pow(col, vec3(0.95));
  
  // Resolume Layer 4 Main visual standard
  gl_FragColor = vec4(col, 1.0);
}