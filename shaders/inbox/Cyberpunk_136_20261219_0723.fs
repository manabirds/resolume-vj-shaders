/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  
  vec3 col = vec3(0.0);
  float audio = pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  if (r > 0.015) {
    float fov = 1.0 / r;
    float cycle = mod(TIME * speed * 2.0, 8.0) / 8.0;
    float z = fov + cycle * 4.0;
    
    float zCell = floor(z * gateDensity);
    float zFract = fract(z * gateDensity);
    
    vec2 pNorm = uv * fov;
    float hD = hexDist(pNorm);
    float ring = abs(hD - 0.85);
    float gate = smoothstep(0.12, 0.0, ring) * smoothstep(0.0, 0.15, zFract) * smoothstep(1.0, 0.85, zFract);
    
    float fog = smoothstep(24.0, 3.0, fov);
    vec3 cCyan = vec3(0.05, 0.95, 1.0);
    vec3 cPink = vec3(1.0, 0.08, 0.6);
    vec3 gateCol = mix(cCyan, cPink, sin(zCell * 0.6 + hueShift * 6.28) * 0.5 + 0.5);
    
    col += gateCol * gate * fog * (1.2 + audio * laserBoost);
    
    float beams = pow(abs(sin(atan(uv.y, uv.x) * 6.0)), 16.0);
    col += cCyan * beams * fog * 0.35 * (1.0 + audio);
  }
  
  col += vec3(0.05, 0.6, 1.0) * exp(-r * 8.0) * glowIntensity;
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
