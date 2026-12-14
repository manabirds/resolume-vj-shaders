/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Metal Industrial Gate",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  // Sliding gates
  float open = (sin(t) * 0.5 + 0.5) * gateOpening;
  vec2 gateUV = uv;
  gateUV.x = abs(gateUV.x) - open;
  
  float panel = step(0.0, gateUV.x) * step(abs(gateUV.y), 0.8);
  
  // 2.5D SDF Normal for metallic lighting
  vec3 N = normalize(vec3(sign(gateUV.x) * 0.5, 0.0, 0.8));
  vec3 L = normalize(vec3(cos(t), sin(t), 1.0));
  
  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 16.0 * metallic);
  
  vec3 gunmetal = vec3(0.15, 0.17, 0.2) * diff + spec * metallic;
  
  // Red laser edge seam
  float seam = smoothstep(0.02, 0.0, abs(gateUV.x));
  vec3 laserCol = vec3(1.0, 0.05, 0.1) * seam * 2.0;
  
  vec3 col = mix(vec3(0.0), gunmetal, panel) + laserCol * glowIntensity;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
