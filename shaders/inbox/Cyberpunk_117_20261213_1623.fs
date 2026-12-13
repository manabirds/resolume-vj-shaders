/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "beamCount", "TYPE": "float", "DEFAULT": 9.0, "MIN": 3.0, "MAX": 17.0 },
    { "NAME": "fanAngle", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanAccent", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaAccent", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.8, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv;
  p.x = abs(p.x); 
  p.y += 0.45; 

  float totalGlow = 0.0;
  vec3 colSum = vec3(0.0);
  float beams = floor(beamCount);

  for (float i = 0.0; i < 17.0; i += 1.0) {
    if (i >= beams) break;
    float idxNorm = i / max(beams - 1.0, 1.0);
    float angle = mix(0.1, fanAngle, idxNorm) + sin(t + i * 0.4) * 0.15;
    vec2 dir = vec2(sin(angle), cos(angle));
    
    float dist = abs(p.x * dir.y - p.y * dir.x) / length(dir);
    float lineGlow = 0.007 / (dist + 0.004);
    lineGlow *= smoothstep(1.8, 0.1, p.y);

    vec3 beamCol = mix(cyanAccent.rgb, magentaAccent.rgb, idxNorm);
    colSum += beamCol * lineGlow * (0.9 + beat * 0.6);
  }

  float originCore = 0.03 / (length(uv - vec2(0.0, -0.45)) + 0.03);
  colSum += mix(cyanAccent.rgb, magentaAccent.rgb, 0.5) * originCore * (1.2 + beat);

  vec3 col = colSum * glowIntensity;
  col = col / (1.0 + col * 0.4);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
