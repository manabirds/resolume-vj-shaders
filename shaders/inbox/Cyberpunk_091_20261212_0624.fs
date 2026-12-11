/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.028, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "neonSpread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.4, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.8, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  
  // Mirror symmetry for mainstage festival impact
  vec2 p = vec2(abs(uv.x), uv.y);
  
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.35;
  vec3 col = vec3(0.0);
  
  // 14 repeating 3D perspective gate slices rushing towards screen
  for (float i = 1.0; i <= 14.0; i += 1.0) {
    if (i > tunnelDepth) break;
    float z = mod(i - loopProgress * 14.0, 14.0);
    float zDist = max(z, 0.25);
    float scale = 1.4 / zDist;
    vec2 gateUV = uv * scale;
    
    // Slight rhythmic twist along depth
    float rotAng = sin((i * 0.3) + loopProgress * 6.2831853) * 0.15;
    float ca = cos(rotAng), sa = sin(rotAng);
    gateUV = mat2(ca, -sa, sa, ca) * gateUV;
    
    float d = abs(sdHexagon(gateUV, 1.0 + beatPulse * 0.2));
    float beam = glowWidth / (d * d + 0.0004);
    
    // Color cycling between electric cyan and hot magenta
    float blendRatio = 0.5 + 0.5 * sin(i * 0.7 + loopProgress * 6.2831853 * 2.0 + hueShift * 6.2831853);
    vec3 beamCol = mix(cyanColor.rgb, magentaColor.rgb, blendRatio);
    
    // Atmospheric perspective fog falloff
    float fog = smoothstep(14.0, 1.0, zDist);
    col += beamCol * beam * fog * (0.045 * laserGlow);
  }
  
  // High-contrast central volumetric bloom
  float centerGlow = 0.015 / (dot(uv, uv) + 0.02);
  col += cyanColor.rgb * centerGlow * (0.15 + beatPulse * 0.2);
  
  // Soft clamp highlight to prevent blinding whiteout
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
