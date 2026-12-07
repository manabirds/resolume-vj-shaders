/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core with 2.5D normal specular lighting and targeting reticles.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "coreScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 6.28318 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.05, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float w) {
  float a = atan(p.y, p.x);
  float d = length(p);
  float tooth = sin(a * teeth) * 0.04;
  return abs(d - (r + tooth)) - w;
}

float map(vec2 p) {
  float t = TIME * speed;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.4);
  
  // Inner core pulse
  float d = abs(length(p) - (0.25 + beat * 0.1)) - 0.02;
  
  // Counter-rotating gear rings
  float a1 = t * 0.6;
  mat2 rot1 = mat2(cos(a1), -sin(a1), sin(a1), cos(a1));
  float g1 = sdGear(rot1 * p, 0.45, gearComplexity, 0.025);
  
  float a2 = -t * 0.45;
  mat2 rot2 = mat2(cos(a2), -sin(a2), sin(a2), cos(a2));
  float g2 = sdGear(rot2 * p, 0.70, gearComplexity * 1.5, 0.035);
  
  // Turbine slots
  float a3 = t * 1.2;
  mat2 rot3 = mat2(cos(a3), -sin(a3), sin(a3), cos(a3));
  vec2 tp = rot3 * p;
  float turbine = abs(sin(atan(tp.y, tp.x) * 8.0)) * 0.03 + abs(length(p) - 0.58) - 0.015;
  
  d = min(d, min(g1, min(g2, turbine)));
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(coreScale, 0.1);
  
  float d = map(uv);
  
  // 2.5D Normal estimation
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    map(uv + eps.xy) - map(uv - eps.xy),
    map(uv + eps.yx) - map(uv - eps.yx),
    0.04
  ));
  
  // Orbiting light
  float lTime = TIME * speed * 0.8 + lightAngle;
  vec3 lp = vec3(cos(lTime) * 0.6, sin(lTime) * 0.6, 0.35);
  vec3 ld = normalize(lp - vec3(uv, 0.0));
  vec3 vd = vec3(0.0, 0.0, 1.0);
  vec3 hd = normalize(ld + vd);
  
  // Shading components
  float diff = max(dot(n, ld), 0.0);
  float spec = pow(max(dot(n, hd), 0.0), 32.0);
  float rim = pow(1.0 - max(dot(n, vd), 0.0), 2.5);
  
  // High-contrast mecha structural mask
  float edge = smoothstep(0.015, 0.001, abs(d));
  float fill = smoothstep(0.02, 0.0, d);
  
  // Reticle crosshair / laser sweep
  float sweepA = TIME * speed * 2.0;
  vec2 sweepDir = vec2(cos(sweepA), sin(sweepA));
  float sweepBeam = max(0.0, dot(normalize(uv + 1e-5), sweepDir));
  sweepBeam = pow(sweepBeam, 24.0) * smoothstep(0.85, 0.1, length(uv));
  
  // Plasma core glow & pulse
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioMed * 0.5);
  float glow = (0.012 / (abs(d) + 0.008)) * (glowIntensity + beat);
  
  // Coloring
  vec3 cPrimary = primaryColor.rgb;
  vec3 cAccent = accentColor.rgb;
  if (hueShift > 0.001) {
    cPrimary = hsv2rgb(fract(vec3(hueShift, 0.8, 1.0)));
    cAccent = hsv2rgb(fract(vec3(hueShift + 0.35, 0.9, 1.0)));
  }
  
  vec3 metal = vec3(0.08, 0.1, 0.13) * diff + vec3(1.0) * spec * 0.85;
  vec3 col = metal * fill;
  col += cPrimary * (edge * 1.5 + rim * 0.8);
  col += cPrimary * glow * 0.5;
  col += cAccent * (sweepBeam * 1.2 + pow(max(0.0, 0.28 - length(uv)), 2.0) * 8.0);
  
  // Mechanical segment notches
  float notch = step(0.6, sin(atan(uv.y, uv.x) * 36.0));
  col += cAccent * notch * smoothstep(0.01, 0.0, abs(length(uv) - 0.82)) * 1.2;
  
  // Anti-whiteout tone mapping
  col = col / (1.0 + col * 0.35);
  
  // Layer 3 overlay alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}