/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // 2.5D SDF Shapes: Interlocking Gears and Rings
  float a1 = a + tLoop;
  float a2 = a - tLoop * 1.5;
  float teeth1 = 0.04 * cos(floor(a1 * gearComplexity / 6.2831853 + 0.5) * 6.2831853);
  float teeth2 = 0.03 * cos(floor(a2 * (gearComplexity * 0.75) / 6.2831853 + 0.5) * 6.2831853);

  float dRing1 = abs(r - 0.45 + teeth1) - 0.025;
  float dRing2 = abs(r - 0.32 + teeth2) - 0.02;
  float dCore = r - (coreRadius + 0.03 * beatPulse);

  // SDF Normals for 3D metallic lighting
  float h = 0.005;
  float dr = (r > 0.001) ? r : 0.001;
  vec2 n2 = uv / dr;
  vec3 n = normalize(vec3(n2 * (r - 0.38), 0.25));
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.6));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(n, halfV), 0.0, 1.0), 32.0 / metallicRoughness);
  float rim = pow(1.0 - clamp(dot(n, viewDir), 0.0, 1.0), 3.0);

  // Masking gear metallic surfaces
  float gearMask = smoothstep(0.004, 0.0, dRing1) + smoothstep(0.004, 0.0, dRing2);
  vec3 baseCol = hsv2rgb(vec3(hueShift, 0.8, 1.0));
  vec3 metalCol = mix(vec3(0.12, 0.15, 0.18), baseCol * 0.7, 0.4) * (diff * 0.8 + 0.2) + vec3(spec * 1.2) + rim * primaryColor.rgb * 0.8;

  // Glowing Core & Reticles
  float coreGlow = exp(-dCore * 14.0) * (0.8 + 0.6 * beatPulse);
  float spokes = smoothstep(0.02, 0.00, abs(sin(a * 4.0 + tLoop * 0.5))) * smoothstep(0.5, 0.2, r);
  float reticle = smoothstep(0.003, 0.0, abs(abs(uv.x) - 0.01)) * smoothstep(0.5, 0.4, r) +
                  smoothstep(0.003, 0.0, abs(abs(uv.y) - 0.01)) * smoothstep(0.5, 0.4, r);

  vec3 finalCol = gearMask * metalCol;
  finalCol += (coreGlow * glowIntensity) * primaryColor.rgb;
  finalCol += spokes * baseCol * 0.7 + reticle * vec3(1.0, 0.3, 0.2) * 0.9;
  finalCol = finalCol / (1.0 + finalCol * 0.35);

  gl_FragColor = vec4(finalCol, 1.0);
}
