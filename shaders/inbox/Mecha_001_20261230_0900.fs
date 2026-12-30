/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Interlocking metallic turbine gears and armored cooling vanes counter-rotate in heavy ratcheted bursts around an overheating plasma core lit by grazing orbiting specular highlights.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "metalShininess", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.75, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.42, 0.1, 1.0] }
  ]
}*/
float ratchetStep(float t) {
  float f = floor(t);
  float m = fract(t);
  return (f + smoothstep(0.55, 0.85, m)) * 6.2831853 / 12.0;
}

float gearSDF(vec2 p, float r, float teeth, float w, float h) {
  float ang = atan(p.y, p.x);
  float rad = length(p);
  float tooth = cos(ang * teeth);
  float d = rad - r - tooth * h;
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;

  float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.4;
  float r1Rot = ratchetStep(TIME * speed * 1.5 + phase * 2.0);
  float r2Rot = -ratchetStep(TIME * speed * 1.2 - phase * 1.5);

  mat2 rot1 = mat2(cos(r1Rot), -sin(r1Rot), sin(r1Rot), cos(r1Rot));
  mat2 rot2 = mat2(cos(r2Rot), -sin(r2Rot), sin(r2Rot), cos(r2Rot));

  vec2 uvGear1 = rot1 * uv;
  vec2 uvGear2 = rot2 * uv;

  float rad = length(uv);
  float ang = atan(uv.y, uv.x);

  // Multistage gears & vanes
  float dGear1 = abs(gearSDF(uvGear1, 0.42, gearTeeth, 0.03, 0.035)) - 0.015;
  float dGear2 = abs(gearSDF(uvGear2, 0.62, gearTeeth * 1.5, 0.02, 0.028)) - 0.012;
  float dCoreRing = abs(rad - 0.22) - 0.01;

  // Vane fins
  float vaneAng = mod(ang + r2Rot * 0.5, 6.2831853 / 16.0) - (3.14159265 / 16.0);
  float dVanes = abs(rad * sin(vaneAng)) - 0.008;
  dVanes = max(dVanes, rad - 0.38);
  dVanes = max(dVanes, 0.24 - rad);

  // Combine mechanical heightfield for normal
  float hField = clamp(1.0 - dGear1 * 25.0, 0.0, 1.0) * 0.4
               + clamp(1.0 - dGear2 * 25.0, 0.0, 1.0) * 0.5
               + clamp(1.0 - dVanes * 35.0, 0.0, 1.0) * 0.35
               + clamp(1.0 - dCoreRing * 35.0, 0.0, 1.0) * 0.6;

  // Pseudo 3D normal lighting
  vec2 eps = vec2(0.004, 0.0);
  float hx = (clamp(1.0 - abs(gearSDF(rot1 * (uv + eps.xy), 0.42, gearTeeth, 0.03, 0.035)) * 25.0, 0.0, 1.0)
            - clamp(1.0 - abs(gearSDF(rot1 * (uv - eps.xy), 0.42, gearTeeth, 0.03, 0.035)) * 25.0, 0.0, 1.0));
  float hy = (clamp(1.0 - abs(gearSDF(rot1 * (uv + eps.yx), 0.42, gearTeeth, 0.03, 0.035)) * 25.0, 0.0, 1.0)
            - clamp(1.0 - abs(gearSDF(rot1 * (uv - eps.yx), 0.42, gearTeeth, 0.03, 0.035)) * 25.0, 0.0, 1.0));
  vec3 norm = normalize(vec3(hx * 8.0, hy * 8.0, 1.0));

  // Orbiting point light
  vec3 lightPos1 = vec3(cos(loopAngle) * 0.6, sin(loopAngle) * 0.6, 0.45);
  vec3 lightPos2 = vec3(cos(loopAngle + 3.14159) * 0.5, sin(loopAngle + 3.14159) * 0.5, 0.35);
  vec3 vDir = vec3(0.0, 0.0, 1.0);

  vec3 lDir1 = normalize(lightPos1 - vec3(uv, 0.0));
  vec3 lDir2 = normalize(lightPos2 - vec3(uv, 0.0));
  float diff = max(dot(norm, lDir1), 0.0) * 0.8 + max(dot(norm, lDir2), 0.0) * 0.5;
  vec3 h1 = normalize(lDir1 + vDir);
  float spec = pow(max(dot(norm, h1), 0.0), 32.0 * metalShininess) * 1.4;

  // Overheating central plasma core
  float coreGlowFactor = exp(-rad * 6.5) * coreGlow * (1.0 + kick * 2.0);
  float coreSpokes = sin(ang * 8.0 + TIME * 4.0) * 0.5 + 0.5;
  coreGlowFactor += exp(-rad * 14.0) * coreSpokes * 1.5;

  vec3 metalCol = vec3(0.18, 0.22, 0.28) + diff * vec3(0.35, 0.4, 0.45) + spec;
  vec3 col = metalCol * hField;
  col += primaryColor.rgb * (clamp(1.0 - dCoreRing * 40.0, 0.0, 1.0) * 1.5 + exp(-dGear1 * 12.0) * 0.3);
  col += accentColor.rgb * coreGlowFactor;
  col += primaryColor.rgb * exp(-abs(rad - 0.42) * 20.0) * 0.4;

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
