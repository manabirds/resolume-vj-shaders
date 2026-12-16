/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.55, 1.0] }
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
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * audioBoost;
  
  float loopDuration = 8.0;
  float loopProgress = mod(TIME * speed, loopDuration) / loopDuration;
  float travelZ = loopProgress * 6.0;
  
  vec3 col = vec3(0.0);
  
  // High-Speed Mirror-Symmetric Hexagonal Tunnel Gates
  const int GATES = 14;
  for (int i = 0; i < GATES; i++) {
    float fi = float(i);
    float zOffset = mod(fi * (6.0 / float(GATES)) - travelZ, 6.0);
    float z = zOffset + 0.45;
    
    vec2 pProj = uv * z;
    float rot = sin((z - travelZ) * 0.4) * 0.3;
    mat2 R = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 pRot = R * pProj;
    
    float hexD = abs(sdHexagon(pRot, 1.05 + 0.1 * sin(z * 2.0 + phase * 6.2831853)));
    float thickness = (0.018 + 0.008 * beatPulse) * (1.0 + 0.4 / z);
    float beam = exp(-hexD / thickness) / (z * 0.75 + 0.25);
    
    vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(z * 1.5 + hueShift * 6.2831853));
    col += gateCol * beam * 0.4 * glowIntensity;
  }
  
  // Sweeping V-Shaped Concert Laser Beams
  vec2 symUv = vec2(abs(uv.x), uv.y);
  for (int l = 0; l < 4; l++) {
    float fl = float(l);
    float sweep = sin(loopProgress * 6.2831853 + fl * 0.8) * 0.45 * laserSpread;
    vec2 laserDir = normalize(vec2(1.0 + sweep, 0.6 + fl * 0.25));
    float dLaser = abs(dot(symUv, vec2(-laserDir.y, laserDir.x)));
    float laserGlow = exp(-dLaser * 55.0) * (1.0 + 1.2 * beatPulse);
    col += secondaryColor.rgb * laserGlow * 0.45 * glowIntensity;
  }
  
  // Center Vanishing Point Horizon Flare
  float centerDist = length(uv);
  col += primaryColor.rgb * exp(-centerDist * 18.0) * (1.2 + 1.5 * beatPulse);
  
  col = col / (1.0 + col * 0.55);
  gl_FragColor = vec4(col, 1.0);
}
