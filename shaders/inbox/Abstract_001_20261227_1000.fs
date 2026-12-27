/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-saturation iridescent plasma ribbons tear diagonally across the entire canvas, folding smoothly into turbulent prismatic eddies sculpted with vivid ridge highlights and deep contrast troughs.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uColorPhase", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28318 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bass = pow(clamp(audioBass * uAudioReact, 0.0, 1.0), 2.5);
  
  // Diagonal sweeping coordinates
  vec2 p = uv + vec2(uv.y * 0.4, -uv.x * 0.4);
  
  // Iterative domain warping with periodic circular time
  vec2 tCirc = vec2(cos(t), sin(t));
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p.x += (0.35 / fi) * sin(fi * 2.5 * p.y + tCirc.x * 1.5 + bass * 0.5) * uTurbulence;
    p.y += (0.35 / fi) * cos(fi * 2.5 * p.x + tCirc.y * 1.5) * uTurbulence;
  }
  
  // Prismatic iridescent spectrum bands
  float stream = sin(p.x * 3.5 + p.y * 2.0);
  float ridge = 1.0 - abs(stream);
  
  vec3 col;
  col.r = 0.5 + 0.5 * sin(p.x * 4.0 + t + uColorPhase);
  col.g = 0.5 + 0.5 * sin(p.y * 4.0 + t + 2.094 + uColorPhase);
  col.b = 0.5 + 0.5 * sin((p.x + p.y) * 3.0 + t + 4.188 + uColorPhase);
  
  col = mix(col * 0.3, col * 1.8, pow(ridge, 2.5));
  
  // Soft vignette to keep edge discipline
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  float vign = smoothstep(0.0, 0.25, normUV.x) * smoothstep(1.0, 0.75, normUV.x) *
               smoothstep(0.0, 0.25, normUV.y) * smoothstep(1.0, 0.75, normUV.y);
  col *= 0.5 + 0.5 * vign;
  
  gl_FragColor = vec4(acesApprox(col), 1.0);
}
