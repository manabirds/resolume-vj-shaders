/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twelve razor-chamfered optical shutter blades slide tangentially around a pure pitch-black central safe zone, igniting crisp specular flares along overlapping mechanical seams as the aperture breathes.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 18.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 48.0, "MIN": 24.0, "MAX": 96.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot2D(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow + 0.3 * audioBass, 0.0, 1.0), 2.5);
  
  // Guaranteed safe opening radius >= 0.35
  float safeGap = max(uOpenAmount, 0.35) + 0.05 * sin(t) + 0.08 * kick;
  
  // Sector fold for shutter blades
  float nBlades = floor(uBlades);
  float sector = 6.2831853 / nBlades;
  float repAng = mod(ang + t * 0.2, sector) - 0.5 * sector;
  vec2 bladeP = rot2D(repAng) * vec2(r, 0.0);
  
  // Overlapping tangent iris blade line
  float tangentLine = bladeP.y - (bladeP.x - safeGap) * 0.42;
  float bladeEdge = smoothstep(2.5 * fwidth(tangentLine), 0.0, abs(tangentLine));
  
  // Outer bezel ring & tick marks
  float rimR = safeGap + 0.28;
  float rimDist = abs(r - rimR);
  float rimLine = smoothstep(2.5 * fwidth(rimDist), 0.0, rimDist);
  
  float tickWave = cos(ang * uTickDensity);
  float ticks = smoothstep(0.8, 0.98, tickWave) * smoothstep(0.04, 0.0, abs(r - (rimR + 0.04)));
  
  // Seam flare accents
  float seamGlow = exp(-abs(bladeP.y) * 22.0) * smoothstep(safeGap, safeGap + 0.25, r);
  
  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colWhite = vec3(0.9, 0.95, 1.0);
  vec3 colSapphire = vec3(0.1, 0.3, 0.85);
  
  vec3 col = bladeEdge * colCyan * 1.2;
  col += seamGlow * colSapphire * 1.5 * uGlow;
  col += (rimLine + ticks * 1.4) * colWhite;
  
  // Protect central DJ logo sanctuary strictly
  col *= smoothstep(safeGap, safeGap + 0.03, r);
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
