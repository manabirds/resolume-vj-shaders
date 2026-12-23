/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Isometric Voxel Ground Field [Layer 2 Background]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  vec2 p = (uv + vec2(0.0, 0.35)) * (8.0 * uScale);
  // 2.5D Isometric hex projection
  vec2 iso = vec2(p.x * 1.7320508 + p.y, p.y * 2.0) * 0.5;
  vec2 id = floor(iso);
  vec2 f = fract(iso) - 0.5;

  float wave = sin(id.x * 0.4 + loopT) * cos(id.y * 0.4 + loopT * 0.5);
  float elev = (wave * 0.5 + 0.5) * (0.8 + kick * 0.4);

  // Facet segmentation
  float f1 = f.y + f.x * 0.57735;
  float f2 = f.y - f.x * 0.57735;
  
  vec3 face = vec3(0.02, 0.02, 0.04);
  vec3 neon = vec3(0.1, 0.5, 0.9);

  if (f1 > 0.0 && f2 > 0.0) {
    face = mix(vec3(0.03, 0.05, 0.08), vec3(0.08, 0.12, 0.18), elev);
    neon = vec3(0.0, 0.8, 0.9);
  } else if (f.x < 0.0) {
    face = mix(vec3(0.01, 0.02, 0.03), vec3(0.04, 0.06, 0.1), elev);
    neon = vec3(0.4, 0.2, 0.8);
  } else {
    face = mix(vec3(0.02, 0.01, 0.03), vec3(0.05, 0.03, 0.08), elev);
    neon = vec3(0.8, 0.4, 0.1);
  }

  float edgeD = min(min(abs(f1), abs(f2)), abs(f.x));
  float edge = 1.0 - smoothstep(0.0, max(fwidth(edgeD)*1.5, 0.03), edgeD);
  float glow = (0.01 / (edgeD + 0.04)) * uGlow * elev;

  vec3 col = face + neon * (edge * 0.8 + glow);
  // Vignette to keep layer 2 subtle and dark at corners
  col *= smoothstep(1.5, 0.4, length(uv));
  gl_FragColor = vec4(col, 1.0);
}
