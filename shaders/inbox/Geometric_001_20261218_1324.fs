/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Tunnel",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  float a = atan(uv.y, uv.x) + t * 0.2;
  float r = length(uv);
  
  // Polar kaleidoscope symmetry
  float sector = tau / sides;
  a = abs(mod(a, sector) - sector * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float tunnelZ = mod(1.0 / (r + 0.05) + t * 0.5, 2.0);
  float ring = abs(sin(tunnelZ * 3.14159 + p.x * 10.0));
  float line = smoothstep(0.05, 0.0, abs(ring - 0.5));
  
  vec3 col = 0.5 + 0.5 * cos(tau * (tunnelZ * 0.2 + hueShift + vec3(0.0, 0.33, 0.67)));
  col *= line * glowIntensity * (1.0 + audioMed * 0.8);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
