/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentLaser", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.02, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.2, 0.22, 0.25, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Interlocking Brutalist sliding gate slabs
  vec2 mUv = vec2(abs(uv.x), uv.y);
  float slide = (gateOpening + beat * 0.1) + sin(t) * 0.12;
  float slabDist = mUv.x - slide;
  float slab = smoothstep(-0.01, 0.01, slabDist);

  // Industrial structural trusses & rhythmic grooved panels
  float ribs = abs(sin(mUv.y * 30.0));
  float panels = abs(sin(mUv.x * 20.0));
  float metalTexture = (ribs * 0.3 + panels * 0.2) * slab;

  // 2.5D SDF Normal computation for directional point lighting
  vec3 norm = normalize(vec3(sign(uv.x) * (1.0 - slab), dFdy(ribs) * 0.2, 0.7));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  float diff = max(0.0, dot(norm, lightDir));
  float spec = pow(max(0.0, dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0))), 18.0) * specularGlow;

  // Core laser seam between heavy blast gates
  float laserSeam = exp(-abs(uv.x) * 45.0) * (1.2 + beat * 1.5);
  float horizontalBeams = exp(-abs(sin(uv.y * pillarCount + t)) * 25.0) * (1.0 - slab);

  vec3 col = (metalColor.rgb + metalTexture * 0.4) * (diff * 0.9 + 0.15);
  col += vec3(spec) * slab;
  col += accentLaser.rgb * (laserSeam * 1.5 + horizontalBeams * 1.1);

  gl_FragColor = vec4(col, 1.0);
}
