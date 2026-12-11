/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "plasmaEnergy", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "specularLevel", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float teeth = floor(gearTeeth);
  float gear1Pattern = sin(a * teeth + loopTheta) * 0.035;
  float dGear1 = abs(r - 0.65 - gear1Pattern) - 0.06;
  
  float gear2Pattern = sin(a * teeth * 0.75 - loopTheta * 1.5) * 0.025;
  float dGear2 = abs(r - 0.42 - gear2Pattern) - 0.04;
  
  float beatPulse = pow(0.5 + 0.5 * cos(loopTheta * 4.0), 4.0) * 0.04 + audioBass * 0.05;
  float dPlasma = abs(r - 0.25 - beatPulse) - 0.015;
  float dCore = length(uv) - 0.1;
  
  vec2 lightPos = vec2(cos(loopTheta) * 0.6, sin(loopTheta) * 0.6);
  vec3 lightDir = normalize(vec3(lightPos - uv, 0.8));
  vec3 norm = normalize(vec3(uv * 2.0, 1.0));
  
  float spec = pow(max(dot(norm, lightDir), 0.0), 30.0 / metallicRoughness) * specularLevel;
  
  float maskGear1 = smoothstep(0.015, -0.015, dGear1);
  float maskGear2 = smoothstep(0.012, -0.012, dGear2);
  vec3 metal = vec3(0.18, 0.22, 0.26) * (0.8 + 0.4 * dot(norm, lightDir)) + spec * vec3(0.9, 0.95, 1.0);
  
  float glowPlasma = exp(-abs(dPlasma) * 55.0) * plasmaEnergy;
  float coreGlow = exp(-dCore * 25.0) * (0.8 + beatPulse * 4.0) * plasmaEnergy;
  
  vec3 plasmaRGB = hsv2rgb(vec3(fract(plasmaColor.r + hueShift), 0.9, 1.0));
  vec3 col = vec3(0.02, 0.03, 0.04);
  
  col = mix(col, metal, maskGear1);
  col = mix(col, metal * 1.15, maskGear2);
  col += plasmaRGB * glowPlasma * 1.4;
  col += vec3(0.9, 0.98, 1.0) * coreGlow;
  
  float reticle = exp(-abs(mod(a + 0.785, 1.570796) - 0.785) * 120.0) * smoothstep(0.8, 0.2, r) * 0.3;
  col += plasmaRGB * reticle;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
