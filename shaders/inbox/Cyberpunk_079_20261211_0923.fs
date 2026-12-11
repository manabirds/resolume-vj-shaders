/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-impact Mainstage EDM Festival Concert Laser Fans Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "beamGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.5 },
    { "NAME": "spreadAngle", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.5;
  
  vec2 p = vec2(abs(uv.x), uv.y + 0.35);
  vec3 col = vec3(0.0);
  
  for(int i = 0; i < 8; i++) {
    float fi = float(i) / 8.0;
    float angle = (fi - 0.5) * spreadAngle + sin(t + fi * 3.14) * 0.25;
    vec2 dir = vec2(cos(angle), sin(angle));
    float distToRay = length(p - dir * max(0.0, dot(p, dir)));
    float intensity = 0.0035 / (distToRay + 0.0015);
    
    vec3 beamCol = hsv2rgb(vec3(fract(0.5 + fi * 0.4 + hueShift), 0.9, 1.0));
    col += beamCol * intensity * beamGlow;
  }
  
  float fog = sin(uv.x * 4.0 + t) * cos(uv.y * 4.0 - t) * 0.5 + 0.5;
  col *= (1.0 + fog * fogDensity * 0.5) * (1.0 + beat);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
