/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "doorOpen", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "specularStrength", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.15, 1.0] },
    { "NAME": "metalDarkness", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.6 }
  ]
}*/
float mapSDF(vec2 p, float openVal) {
  vec2 ap = abs(p);
  float gateHole = max(ap.x - openVal, ap.y - 0.85);
  float monolith = max(ap.x - 1.25, ap.y - 1.25);
  float rib = abs(fract(ap.y * 6.0) - 0.5) - 0.12;
  float slab = max(monolith, -gateHole);
  return max(slab, -rib * 0.08);
}

vec3 calcNormal(vec2 p, float openVal) {
  vec2 eps = vec2(0.005, 0.0);
  float d = mapSDF(p, openVal);
  float nx = mapSDF(p + eps.xy, openVal) - mapSDF(p - eps.xy, openVal);
  float ny = mapSDF(p + eps.yx, openVal) - mapSDF(p - eps.yx, openVal);
  return normalize(vec3(nx, ny, 0.04));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass);

  float open = doorOpen + sin(t) * 0.2 + beat * 0.1;
  float d = mapSDF(uv, open);
  vec3 n = calcNormal(uv, open);

  vec3 lightPos = vec3(cos(t) * 0.9, sin(t) * 0.6, 0.65);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);

  float diff = max(dot(n, lightDir), 0.05);
  float spec = pow(max(dot(n, halfDir), 0.0), 32.0) * specularStrength;
  float rim = pow(1.0 - max(dot(n, viewDir), 0.0), 2.5);

  vec3 metal = vec3(metalDarkness) * diff + vec3(0.85, 0.9, 0.95) * spec + vec3(0.2, 0.25, 0.3) * rim;

  float centerLaser = smoothstep(0.02, 0.0, abs(uv.x) - (open - 0.01));
  float horizBeam = smoothstep(0.015, 0.0, abs(uv.y - sin(t * 2.0) * 0.4));
  float glow = (0.015 / (abs(abs(uv.x) - open) + 0.01)) * laserGlow;

  vec3 beamCol = accentColor.rgb * (centerLaser * 0.7 + horizBeam * 0.9 + glow * 1.5) * (1.0 + beat);
  vec3 finalCol = mix(beamCol, metal, step(0.0, d));
  finalCol += beamCol * 0.4;
  finalCol = finalCol / (1.0 + finalCol * 0.45);

  gl_FragColor = vec4(finalCol, 1.0);
}
