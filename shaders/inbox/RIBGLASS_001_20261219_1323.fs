/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Fluted Ribbed Glass Refraction & Iridescent Fluid",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float midReact = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.0);

  // Fluted cylindrical rib normals
  float ribCoord = uv.x * uRibs;
  float ribFract = fract(ribCoord) - 0.5;
  float ribNormalX = ribFract * 2.0;
  float ribZ = sqrt(max(0.001, 1.0 - ribNormalX * ribNormalX));

  // Refraction displacement with chromatic dispersion
  float refr = (uRefraction + midReact * 0.15) * ribNormalX;
  vec2 flowUV = uv + vec2(refr, sin(uv.x * 4.0 + loopTau) * 0.08);

  // Flowing iridescent liquid simulation
  float v1 = sin(flowUV.x * 3.5 + cos(flowUV.y * 4.0 + loopTau));
  float v2 = cos(flowUV.y * 5.0 + sin(flowUV.x * 2.5 + loopTau * 1.5));
  float flowField = (v1 + v2) * 0.5 * uIridescence;

  vec3 palA = vec3(0.5, 0.5, 0.5);
  vec3 palB = vec3(0.5, 0.5, 0.5);
  vec3 palC = vec3(1.0, 1.0, 1.0);
  vec3 palD = vec3(0.0 + hueShift, 0.33, 0.67);

  // Chromatic dispersion sampling
  vec3 col;
  col.r = cosinePalette(flowField + refr * 0.4 + 0.03, palA, palB, palC, palD).r;
  col.g = cosinePalette(flowField, palA, palB, palC, palD).g;
  col.b = cosinePalette(flowField - refr * 0.4 - 0.03, palA, palB, palC, palD).b;

  // Glass cylindrical specular highlight
  float spec = pow(max(0.0, ribZ * (0.6 + 0.4 * sin(flowUV.y * 8.0 + loopTau))), 16.0);
  col += vec3(0.9, 0.95, 1.0) * spec * 1.2;

  // Dark bevel rib edge shadows
  float edgeShadow = smoothstep(0.48, 0.35, abs(ribFract));
  col *= mix(0.2, 1.0, edgeShadow);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
