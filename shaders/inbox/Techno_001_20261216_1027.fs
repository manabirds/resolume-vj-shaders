/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.12, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioKick", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioKick * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;

  vec3 col = vec3(0.0);
  vec2 p = abs(uv);
  
  // Interlocking heavy blast doors
  float slide = sin(tLoop) * 0.15 + beat * 0.08;
  p.x -= (0.45 * gateWidth + slide);

  // Multi-tier structural pillars
  float pillar1 = boxSDF(p - vec2(0.0, 0.0), vec2(0.2, 0.85));
  float pillar2 = boxSDF(p - vec2(0.22, 0.0), vec2(0.06, 0.95));
  
  // 2.5D SDF Normal illumination
  vec2 eps = vec2(0.005, 0.0);
  vec3 nml = normalize(vec3(
    boxSDF(p + eps.xy, vec2(0.2, 0.85)) - boxSDF(p - eps.xy, vec2(0.2, 0.85)),
    boxSDF(p + eps.yx, vec2(0.2, 0.85)) - boxSDF(p - eps.yx, vec2(0.2, 0.85)),
    0.15
  ));
  
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.8));
  float diff = max(dot(nml, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, nml), vec3(0.0, 0.0, 1.0)), 0.0), 30.0);

  // Gunmetal base color
  vec3 metal = vec3(0.18, 0.2, 0.24) * (0.4 + 0.6 * diff) + spec * metallic * vec3(0.9, 0.92, 0.95);
  col = mix(col, metal, smoothstep(0.01, -0.01, min(pillar1, pillar2)));

  // Sharp high-voltage neon warning seam
  float laserSeam = abs(abs(uv.x) - (0.45 * gateWidth + slide - 0.2)) - 0.008;
  float seamGlow = (0.012 * neonGlow) / (max(laserSeam, 0.001) + 0.008);
  col += accentColor.rgb * seamGlow;

  // Industrial floor horizontal grid laser
  float floorGrid = abs(sin(uv.y * 30.0 + tLoop * 4.0)) * smoothstep(0.2, 0.8, abs(uv.y));
  col += accentColor.rgb * floorGrid * 0.15 * neonGlow;

  col = mix(col, col.gbr, hueShift);
  gl_FragColor = vec4(col, 1.0);
}
