/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float horizon = 0.05;
  float dy = horizon - uv.y;
  
  vec3 col = vec3(0.0);
  float audio = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  
  if (dy > 0.002) {
    float z = 1.0 / dy;
    float cycle = mod(TIME * speed * uSpeed, 8.0) / 8.0;
    float zScrolled = z + cycle * 4.0;
    
    vec2 p = vec2(uv.x * z, zScrolled);
    float side = abs(uv.x * z);
    float mtn = sin(p.x * 0.8) * cos(p.y * 0.5) + sin(p.x * 1.6 + p.y * 0.3) * 0.5;
    mtn *= smoothstep(0.4, 2.5, side) * uMountainHeight;
    
    vec2 gridCoord = (p + vec2(0.0, mtn * 2.0)) * uGridDensity;
    vec2 g = abs(fract(gridCoord - 0.5) - 0.5) / max(fwidth(gridCoord), vec2(0.001));
    float line = 1.0 - min(min(g.x, g.y), 1.0);
    
    float pulse = smoothstep(0.0, 0.4, sin(p.y * 0.7 - TIME * 4.0)) * audio * 1.5;
    vec3 lineColor = mix(vec3(0.05, 0.8, 1.0), vec3(0.9, 0.3, 1.0), sin(p.y * 0.2 + hueShift * 6.28) * 0.5 + 0.5);
    
    float fog = smoothstep(28.0, 4.0, z);
    col = (lineColor + pulse) * line * fog * 1.4;
  }
  
  float hGlow = exp(-abs(uv.y - horizon) * 18.0) * uHorizonGlow;
  col += vec3(0.1, 0.65, 1.0) * hGlow * (1.0 + audio * 1.2);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
