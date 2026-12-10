/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy brutalist sliding blast monoliths with directional metal specular and laser accents",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "metalSpecular", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] },
    { "NAME": "metalTint", "TYPE": "color", "DEFAULT": [0.55, 0.6, 0.65, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.1 + 0.3 * audioBass);
  
  float slide = (sin(t) * 0.5 + 0.5) * gateOpening + beat * 0.05;
  
  vec2 pLeft = uv - vec2(-0.4 - slide, 0.0);
  vec2 pRight = uv - vec2(0.4 + slide, 0.0);
  
  float bL = sdBox(pLeft, vec2(0.35, 0.8));
  float bR = sdBox(pRight, vec2(0.35, 0.8));
  float dGate = min(bL, bR);
  
  float ribs = sin(uv.y * 35.0) * 0.015;
  dGate += ribs;
  
  vec3 n = vec3(0.0, 0.0, 1.0);
  float eps = 0.005;
  n.x = (min(sdBox(pLeft + vec2(eps, 0.0), vec2(0.35, 0.8)), sdBox(pRight + vec2(eps, 0.0), vec2(0.35, 0.8))) - dGate) / eps;
  n.y = (min(sdBox(pLeft + vec2(0.0, eps), vec2(0.35, 0.8)), sdBox(pRight + vec2(0.0, eps), vec2(0.35, 0.8))) - dGate) / eps;
  n = normalize(n);
  
  vec3 lightDir = normalize(vec3(cos(t * 1.5), 0.6, 0.8));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * metalSpecular;
  
  vec3 col = vec3(0.0);
  float gateMask = smoothstep(0.005, -0.005, dGate);
  col += metalTint.rgb * (diff * 0.6 + 0.15) * gateMask + vec3(1.0) * spec * gateMask;
  
  float edgeL = smoothstep(0.02, 0.0, abs(pLeft.x - 0.35)) * step(abs(pLeft.y), 0.8);
  float edgeR = smoothstep(0.02, 0.0, abs(pRight.x + 0.35)) * step(abs(pRight.y), 0.8);
  col += laserColor.rgb * (edgeL + edgeR) * laserGlow * 1.2;
  
  float centerLaser = 0.004 / (abs(uv.x) + 0.005) * smoothstep(0.85, 0.0, abs(uv.y));
  col += laserColor.rgb * centerLaser * (0.6 + 0.4 * sin(t * 3.0));
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
