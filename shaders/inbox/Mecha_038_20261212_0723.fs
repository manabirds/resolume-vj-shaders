/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.15, "MAX": 0.6 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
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
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.6;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Outer Gear 1
  float gear1Rot = a + loopT;
  float tooth1 = sin(gear1Rot * gearTeeth) * 0.03;
  float dGear1 = abs(r - 0.78) - 0.05 - tooth1;
  
  // Inner Gear 2 (counter-rotating)
  float gear2Rot = a - loopT * 1.5;
  float tooth2 = sin(gear2Rot * (gearTeeth * 0.75)) * 0.025;
  float dGear2 = abs(r - 0.52) - 0.04 - tooth2;
  
  // Turbine Blades
  float bladeA = mod(a + loopT * 0.5, 6.2831853 / 8.0) - (3.1415926 / 8.0);
  float dBlade = max(abs(sin(bladeA) * r) - 0.015, abs(r - 0.38) - 0.1);
  
  // 2.5D Surface Normal shading on gears
  vec2 eps = vec2(0.003, 0.0);
  float gDist = min(dGear1, min(dGear2, dBlade));
  vec3 n = normalize(vec3(
    sin((r + eps.x) * 40.0) - sin((r - eps.x) * 40.0),
    sin((a + eps.x) * 10.0) - sin((a - eps.x) * 10.0),
    0.08
  ));
  
  vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT), 0.7));
  vec3 halfV = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, halfV), 0.0), metallicRoughness);
  vec3 metalCol = (vec3(0.18, 0.2, 0.24) + vec3(0.4) * diff + vec3(0.7) * spec);
  
  float gearMask = smoothstep(0.01, -0.01, gDist);
  
  // Central Plasma Reactor & Pulsing Energy Core
  float coreDist = r - (coreRadius + beat * 0.04);
  float plasmaFlare = 0.02 / (abs(coreDist) + 0.015);
  float innerPlasma = smoothstep(0.02, -0.02, coreDist) * (1.2 + 0.5 * sin(r * 40.0 - loopT * 4.0));
  
  // Sweeping reticle crosshairs
  float crossHair = smoothstep(0.004, 0.0, min(abs(uv.x), abs(uv.y))) * step(r, 0.85) * 0.7;
  
  vec3 glowColor = hsv2rgb(vec3(fract(hueShift + 0.55), 0.9, 1.0)) * coreColor.rgb;
  vec3 col = metalCol * gearMask;
  col += glowColor * (plasmaFlare * plasmaGlow + innerPlasma * 0.9);
  col += glowColor * (crossHair * plasmaGlow);
  
  // Background darkness
  col += vec3(0.02, 0.02, 0.03) * (1.0 - gearMask);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
