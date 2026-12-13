/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  // Monolith Blast Gates Opening/Closing symmetrically
  float slide = sin(t) * 0.25;
  vec2 pLeft = uv - vec2(-gateWidth - slide, 0.0);
  vec2 pRight = uv - vec2(gateWidth + slide, 0.0);

  // Monolith 2.5D SDFs
  float dL = max(abs(pLeft.x) - 0.35, abs(pLeft.y) - 0.85);
  float dR = max(abs(pRight.x) - 0.35, abs(pRight.y) - 0.85);
  float dMonolith = min(dL, dR);

  vec3 col = vec3(0.015);

  // Brushed metal 3D point light shading
  vec3 lightPos = vec3(cos(t * lightAngle) * 1.5, sin(t * lightAngle) * 1.2, 0.8);
  vec3 norm = normalize(vec3(dFdx(dMonolith), dFdy(dMonolith), 0.15));
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(norm, halfV), 0.0), 16.0 / metalRoughness);

  if (dMonolith < 0.0) {
    vec3 gunmetal = vec3(0.18, 0.2, 0.22);
    col = gunmetal * (diff * 0.8 + 0.2) + vec3(spec * 0.6);
    // Industrial horizontal panel grooves
    float groove = smoothstep(0.03, 0.0, abs(fract(uv.y * 14.0) - 0.5));
    col -= vec3(groove * 0.15);
  }

  // Laser Red industrial neon seams & vertical hazard beams
  float seamGlow = 0.012 / (abs(dMonolith) + 0.02) * laserGlow;
  vec3 accentLaser = hsv(0.0 + hueShift, 0.95, 1.0);
  col += accentLaser * seamGlow;

  // Center glowing energy aperture
  float centerAperture = 0.02 / (length(uv) + 0.05) * (1.0 + beat * 1.5) * laserGlow;
  vec3 apertureCyan = hsv(0.52 + hueShift, 0.85, 1.0);
  col += apertureCyan * centerAperture;

  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
