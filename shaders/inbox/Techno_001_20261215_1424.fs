/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.05, "MAX": 0.9 },
    { "NAME": "metalShininess", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "accentLaserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  vec2 p = uv;
  vec2 symP = vec2(abs(p.x), p.y);
  
  // Sliding industrial blast gates
  float open = gateOpening + sin(t) * 0.15 + beat * 0.1;
  float dPlate1 = boxSDF(symP - vec2(open + 0.55, 0.0), vec2(0.5, 0.9));
  float dPlate2 = boxSDF(symP - vec2(open + 0.95, 0.0), vec2(0.3, 0.8));
  
  // Interlocking heavy teeth notches
  float notch = sin(symP.y * 22.0) * 0.03;
  float dGate = min(dPlate1 + notch, dPlate2);
  
  vec3 col = vec3(0.0);
  
  if (dGate < 0.0) {
    // Brushed steel metallic directional shading
    vec2 g = vec2(dFdx(dGate), dFdy(dGate));
    vec3 n = normalize(vec3(-g * 25.0, 1.0));
    
    float lA = lightAngle * 6.2831853 + t * 0.5;
    vec3 lp = normalize(vec3(cos(lA), sin(lA), 0.7));
    float diff = max(dot(n, lp), 0.0);
    
    float brush = sin(uv.y * 300.0) * 0.06;
    vec3 ref = reflect(-lp, n);
    float spec = pow(max(ref.z, 0.0), 32.0) * metalShininess;
    
    vec3 gunmetal = vec3(0.18, 0.20, 0.22) + brush;
    col = gunmetal * (0.3 + 0.7 * diff) + vec3(0.9, 0.95, 1.0) * spec;
  }
  
  // Electric neon rim lasers through the gate seam
  float seam = abs(symP.x - open);
  vec3 laserCol = hsv2rgb(vec3(hueShift, 0.9, 1.0));
  col += laserCol * (0.012 / (seam + 0.005)) * accentLaserGlow * (1.0 + beat * 0.8);
  
  // Industrial grid lines
  float grid = abs(sin(symP.y * 40.0));
  col += vec3(0.05, 0.07, 0.08) * smoothstep(0.95, 1.0, grid);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
