/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Tunnel",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "zoomScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  float r = length(uv) * zoomScale;
  float a = atan(uv.y, uv.x);
  
  // Kaleidoscope symmetry
  float N = floor(symmetry);
  a = mod(a, tau / N) - (tau / (2.0 * N));
  a = abs(a);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  p += vec2(cos(t), sin(t)) * 0.1;
  
  float pattern = 0.0;
  for(int i = 1; i <= 4; i++) {
    float fi = float(i);
    float shape = abs(sin(p.x * 10.0 * fi + t) * cos(p.y * 10.0 * fi - t));
    pattern += smoothstep(0.02, 0.0, abs(shape - 0.3) / (fi * 5.0));
  }
  
  vec3 col = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + t + r * 4.0 + hueShift * tau);
  col *= pattern * glowIntensity;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
