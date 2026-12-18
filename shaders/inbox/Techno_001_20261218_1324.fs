/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Metal Gate Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  // Safe central opening (empty center)
  float centerDist = length(uv);
  if(centerDist < 0.25) {
    gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
    return;
  }
  
  vec2 st = uv * scale;
  float slide = sin(t + floor(st.y) * 1.57) * 0.5;
  st.x += slide;
  
  vec2 id = floor(st);
  vec2 gv = fract(st) - 0.5;
  
  float box = max(abs(gv.x) - gateWidth, abs(gv.y) - 0.45);
  float d = abs(box);
  
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.0));
  vec3 n = normalize(vec3(gv.x, gv.y, 0.1));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(diff, 16.0);
  
  vec3 baseMetal = vec3(0.15, 0.18, 0.2) * (diff + 0.2) + vec3(spec * 0.5);
  vec3 neonRed = vec3(1.0, 0.1, 0.2);
  neonRed.rgb = mix(neonRed, neonRed.gbr, hueShift);
  
  float edgeGlow = smoothstep(0.04, 0.0, d) * glowIntensity;
  vec3 col = baseMetal * step(box, 0.0) + neonRed * edgeGlow * (1.0 + audioBass * 0.5);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
