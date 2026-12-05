/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "circuitDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobePulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lightOrbitSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t, float shift) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + shift;
  return a + b * cos(6.28318 * (c * t + d));
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float mapSDF(vec2 p, float t) {
  p /= gateScale;
  float d = 10.0;
  vec2 pSym = vec2(abs(p.x), p.y);
  float slide = sin(t * 1.5) * 0.25 + 0.3;
  
  // Interlocking heavy blast gates
  vec2 g1 = pSym - vec2(0.6 + slide, 0.0);
  float gateL = sdBox(g1, vec2(0.55, 1.2));
  // Gate stepped notches
  float notch1 = sdBox(g1 - vec2(-0.4, 0.4), vec2(0.2, 0.25));
  float notch2 = sdBox(g1 - vec2(-0.4, -0.4), vec2(0.2, 0.25));
  gateL = max(gateL, -notch1);
  gateL = max(gateL, -notch2);
  
  // Structural cross trusses
  vec2 tp = pSym - vec2(1.2, 0.0);
  tp.y = mod(tp.y + 0.25, 0.5) - 0.25;
  float truss = max(abs(tp.x + tp.y) - 0.035, abs(tp.x - tp.y) - 0.035);
  truss = max(truss, abs(pSym.x - 1.2) - 0.25);
  
  // Industrial central lock pillars
  vec2 cp = p;
  cp.y = mod(cp.y + t * 0.4, 0.6) - 0.3;
  float pil = sdBox(vec2(abs(cp.x) - 0.25, cp.y), vec2(0.04, 0.2));
  
  d = min(gateL, truss);
  d = min(d, pil);
  return d * gateScale;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  float d = mapSDF(uv, t);
  
  // 2.5D Normal via SDF gradient
  vec2 e = vec2(0.003, 0.0);
  vec3 norm = normalize(vec3(d - mapSDF(uv - e.xy, t), d - mapSDF(uv - e.yx, t), 0.02));
  
  // Orbiting industrial point light
  vec3 lightPos = vec3(cos(t * lightOrbitSpeed) * 0.9, sin(t * lightOrbitSpeed * 0.8) * 0.6, 0.35);
  vec3 p3 = vec3(uv, 0.0);
  vec3 lightDir = normalize(lightPos - p3);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  
  // Brushed metal base shading
  float diff = clamp(dot(norm, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(norm, halfDir), 0.0, 1.0), 32.0) * metalReflect;
  
  // Circuit panel ribbed textures
  float ribs = sin(uv.y * circuitDensity * 20.0) * 0.5 + 0.5;
  float panelNoise = step(0.65, fract(sin(dot(floor(uv * circuitDensity), vec2(12.9898, 78.233))) * 43758.5453));
  
  // Gunmetal base structure
  vec3 baseMetal = vec3(0.12, 0.14, 0.17) * (diff + 0.15) + spec * vec3(0.85, 0.9, 0.95);
  baseMetal += panelNoise * ribs * 0.12 * vec3(0.3, 0.4, 0.5);
  
  // Sharp neon rim edges & laser highlights
  float edge = 1.0 - smoothstep(0.0, 0.02, abs(d));
  float core = smoothstep(0.0, -0.015, d);
  
  // Strobe pulse (default 0.0 = solid)
  float pulseMod = 1.0 + strobePulse * sin(t * 25.0) * 0.5;
  
  // Vivid laser accent colors (Cyan / Red dual tone)
  vec3 neonCyan = palette(0.55 + uv.y * 0.2, hueShift);
  vec3 neonRed  = palette(0.05 + uv.x * 0.2, hueShift);
  vec3 laserCol = mix(neonCyan, neonRed, step(0.0, uv.x)) * laserGlow * pulseMod;
  
  // Assemble final composition
  vec3 col = baseMetal * core;
  col += edge * laserCol * 1.6;
  
  // Outer proximity laser ambient glow
  float glow = exp(-max(d, 0.0) * 18.0) * laserGlow;
  col += laserCol * glow * 0.45;
  
  // Center clear zone to frame central DJ/Logo on other layers
  float centerMask = smoothstep(0.15, 0.4, length(uv));
  col *= centerMask;
  
  // Layer 3 Add/Screen overlay safe alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}