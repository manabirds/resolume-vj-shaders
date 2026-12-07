/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateSpread", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "wireframeScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.1, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 rotateHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosAngle = cos(h * 6.2831853);
  return c * cosAngle + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosAngle);
}

float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float segmentSDF(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

float sceneHeight(vec2 uv, float t, float beat) {
  vec2 p = uv;
  vec2 ap = abs(p);
  
  // Central blast gate monoliths
  float slide = (gateSpread * 0.45 + beat * 0.15) * (0.8 + 0.3 * sin(t * 1.5));
  vec2 gp = p;
  gp.x = abs(gp.x) - slide;
  float monolith = boxSDF(gp - vec2(0.5, 0.0), vec2(0.35, 0.75));
  
  // Serrated interlocking teeth
  float teeth = sin(gp.y * 18.0) * 0.04;
  monolith += teeth;
  
  // Industrial diagonal structural trusses
  vec2 tp = mod(uv * (wireframeScale * 0.5) + vec2(t * 0.2, 0.0), 1.0) - 0.5;
  float diag1 = abs(tp.x + tp.y) - 0.035;
  float diag2 = abs(tp.x - tp.y) - 0.035;
  float truss = min(diag1, diag2);
  float trussMask = smoothstep(0.2, 0.6, length(uv));
  
  float hGate = smoothstep(0.04, -0.01, monolith);
  float hTruss = smoothstep(0.02, 0.0, truss) * trussMask * 0.4;
  
  return max(hGate, hTruss);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.4;
  
  // 2.5D SDF Normal Estimation
  vec2 e = vec2(0.003, 0.0);
  float h = sceneHeight(uv, t, beat);
  float hx = sceneHeight(uv + e.xy, t, beat) - sceneHeight(uv - e.xy, t, beat);
  float hy = sceneHeight(uv + e.yx, t, beat) - sceneHeight(uv - e.yx, t, beat);
  vec3 norm = normalize(vec3(-hx * 35.0, -hy * 35.0, 1.0));
  
  // Orbiting industrial point light
  vec3 lightPos = vec3(cos(t * 1.2) * 0.8, sin(t * 0.9) * 0.6, 0.5 + beat * 0.2);
  vec3 p3 = vec3(uv, h * 0.15);
  vec3 lDir = normalize(lightPos - p3);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  // Shading calculations
  float diff = max(dot(norm, lDir), 0.0);
  float spec = pow(max(dot(norm, hDir), 0.0), 24.0) * specularBoost;
  
  // Edge neon laser rims
  float edge = clamp(length(vec2(hx, hy)) * 8.0, 0.0, 1.0);
  vec3 nColor = rotateHue(neonColor.rgb, hueShift);
  vec3 aColor = rotateHue(accentColor.rgb, hueShift + 0.5);
  vec3 baseMetal = vec3(0.07, 0.08, 0.09) + vec3(0.12) * diff;
  
  // Combine metal, sharp neon glow, and high-intensity lasers
  vec3 col = baseMetal * h;
  col += vec3(0.85, 0.9, 0.95) * spec * (0.6 + h * 0.4);
  col += nColor * (edge * 1.6 + pow(edge, 4.0) * 2.0);
  
  // Pulsing laser guide rails
  float rail = smoothstep(0.015, 0.0, abs(abs(uv.x) - 0.72));
  rail += smoothstep(0.012, 0.0, abs(uv.y) - 0.75);
  col += aColor * rail * (1.2 + beat * 1.5);
  
  // Center safe clearance vignette so overlay blends clean
  col *= smoothstep(0.0, 0.15, length(uv) + 0.05);
  
  // Layer 3 dynamic max-channel alpha for pure black Add/Screen transparency
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}