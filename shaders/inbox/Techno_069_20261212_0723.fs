/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.1, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beatPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * beatPulse + audioBass * 0.4;
  
  vec2 p = uv;
  vec2 pSym = vec2(abs(p.x), p.y);
  
  float slide = sin(t) * 0.15 * (1.0 + beat * 0.3);
  vec2 gatePos = pSym - vec2(gateWidth + slide, 0.0);
  float dPillar = boxSDF(gatePos, vec2(0.2, 0.95));
  
  vec2 beamPos = pSym - vec2(0.3, 0.0);
  float dBeam1 = boxSDF(beamPos - vec2(0.0, 0.45), vec2(0.28, 0.08));
  float dBeam2 = boxSDF(beamPos + vec2(0.0, 0.45), vec2(0.28, 0.08));
  float dStructure = min(dPillar, min(dBeam1, dBeam2));
  
  // Circuit / Truss cutouts
  float cuts = sin(p.y * 30.0) * 0.02 + cos(pSym.x * 24.0) * 0.02;
  dStructure += cuts;
  
  // Orbiting 3D light for brushed metallic normal shading
  vec3 lightPos = vec3(cos(t) * 1.2, sin(t * 2.0) * 0.8, 0.6 + beat * 0.2);
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    boxSDF(pSym + eps.xy - vec2(gateWidth + slide, 0.0), vec2(0.2, 0.95)) - boxSDF(pSym - eps.xy - vec2(gateWidth + slide, 0.0), vec2(0.2, 0.95)),
    boxSDF(pSym + eps.yx - vec2(gateWidth + slide, 0.0), vec2(0.2, 0.95)) - boxSDF(pSym - eps.yx - vec2(gateWidth + slide, 0.0), vec2(0.2, 0.95)),
    0.04
  ));
  
  vec3 pos3D = vec3(p, 0.0);
  vec3 lDir = normalize(lightPos - pos3D);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), specularPower);
  
  vec3 metalCol = vec3(0.12, 0.14, 0.16) + vec3(0.35, 0.38, 0.42) * diff + vec3(0.7) * spec;
  float structMask = smoothstep(0.01, -0.01, dStructure);
  
  // Central blast fissure and vertical laser wires
  float centerLaser = 0.008 / (abs(p.x) + 0.003);
  float edgeBevel = smoothstep(0.03, 0.0, abs(dStructure));
  
  vec3 accent = hsv2rgb(vec3(fract(hueShift + 0.98), 0.9, 1.0)) * accentColor.rgb;
  vec3 col = metalCol * structMask;
  col += accent * centerLaser * laserGlow * (0.8 + beat * 0.6);
  col += accent * edgeBevel * laserGlow * 1.5;
  
  // High-contrast background vignette
  col += vec3(0.01, 0.02, 0.03) * (1.0 - structMask);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
