/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-saturation Neon Plasma Vortex & Aurora Wave Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "waveComplexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "brightness", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.00, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + audioBass * 0.4);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Logarithmic spiral vortex twist
  float swirl = a + r * swirlTwist + tCircle.x * 0.8;
  vec2 p = vec2(cos(swirl), sin(swirl)) * r * waveComplexity;
  
  // Multi-frequency seamless harmonic plasma
  float v1 = sin(p.x * 2.0 + tCircle.y * 1.5);
  float v2 = cos(p.y * 2.0 + tCircle.x * 1.5);
  float v3 = sin((p.x + p.y) * 1.8 + tCircle.x + beat);
  
  float plasma = (v1 + v2 + v3) * 0.333;
  
  // Domain warp layer
  vec2 warp = vec2(sin(p.y + tCircle.x), cos(p.x - tCircle.y)) * 0.6;
  float aurora = sin(length(p + warp) * 2.5 - tCircle.y * 2.0);
  
  // Rich vibrant coloring
  float colorIndex = fract(plasma * 0.5 + aurora * 0.5 + r * 0.4 + hueShift);
  vec3 col = palette(colorIndex);
  
  // Saturate & balance
  vec3 gray = vec3(dot(col, vec3(0.299, 0.587, 0.114)));
  col = mix(gray, col, colorSaturation) * brightness;
  
  // Center soft dampening so logos in Layer 2 stay legible
  col *= smoothstep(0.02, 0.35, r) * 0.85 + 0.15;
  
  // Soft highlight compression & strict Layer 2 full opacity
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
