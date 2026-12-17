/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.15 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sym = floor(symmetry);
  a = abs(mod(a + t * 0.2, 6.2831853 / sym) - 3.14159265 / sym);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  float ring = sin(r * ringDensity - t * 2.0);
  float spokes = sin(p.y * 30.0 + sin(t + r * 5.0));
  float pattern = abs(ring * spokes);
  
  float line = smoothstep(glowWidth, 0.0, pattern);
  float beat = pow(audioMed, 2.0) * audioBoost;
  
  vec3 c1 = vec3(1.0, 0.4, 0.1);
  vec3 c2 = vec3(0.2, 0.8, 1.0);
  vec3 col = mix(c1, c2, sin(r * 8.0 - t) * 0.5 + 0.5) * line * (1.2 + beat * 2.0);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
