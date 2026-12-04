/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core with 2.5D normal lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "plasmaEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "metalSpecular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gearDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 },
    { "NAME": "pulseRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "lightOrbitAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.2831 }
  ]
}*/

vec3 palette(float t, vec3 c) {
  return c + vec3(0.5) * cos(6.28318 * (t + vec3(0.0, 0.33, 0.67)));
}

mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float mapMecha(vec2 p, float t) {
  float r = length(p);
  float a = atan(p.y, p.x);
  
  // Inner Gear
  float teeth1 = cos(a * 12.0 * gearDensity - t * 2.0) * 0.035;
  float dGear1 = abs(r - (0.35 + teeth1)) - 0.04;
  
  // Outer Counter-Rotating Gear
  float teeth2 = cos(a * 24.0 * gearDensity + t * 1.5) * 0.03;
  float dGear2 = abs(r - (0.75 + teeth2)) - 0.05;
  
  // Turbine Blades
  float blades = abs(sin(a * 8.0 - t * 0.8)) * 0.05;
  float dBlades = max(abs(r - 0.55) - 0.08, blades - 0.02);
  
  // Chassis Notches
  float dNotch = abs(cos(a * 6.0)) * 0.04 + abs(r - 0.95) - 0.03;
  
  return min(min(dGear1, dGear2), min(dBlades, dNotch));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= 2.2 / max(coreScale, 0.1);
  
  float t = TIME * speed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // 2.5D Height / Surface Distance
  float d = mapMecha(uv, t);
  float h = smoothstep(0.04, -0.01, d);
  
  // Dynamic 2.5D Normal via gradient
  vec2 eps = vec2(0.005, 0.0);
  float dX = mapMecha(uv + eps.xy, t) - mapMecha(uv - eps.xy, t);
  float dY = mapMecha(uv + eps.yx, t) - mapMecha(uv - eps.yx, t);
  vec3 n = normalize(vec3(-dX, -dY, 0.08));
  
  // Orbiting Point Light & Specular
  float lAng = t * 1.2 + lightOrbitAngle;
  vec3 lightPos = vec3(cos(lAng) * 0.8, sin(lAng) * 0.8, 0.6);
  vec3 pos = vec3(uv, h * 0.15);
  vec3 lDir = normalize(lightPos - pos);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), 24.0) * metalSpecular;
  float rim = pow(1.0 - max(dot(n, vDir), 0.0), 3.0);
  
  // Metallic Structure Shading
  vec3 mechaCol = vec3(0.1, 0.13, 0.18) + diff * vec3(0.3, 0.35, 0.45) + spec * vec3(0.85, 0.95, 1.0);
  
  // Reactor Plasma Energy (Center Core & Ring Pulse)
  float pulse = 0.5 + 0.5 * sin(t * 4.0 * pulseRate - r * 8.0);
  float coreGlow = 0.05 / (r * r + 0.04) * plasmaEnergy;
  float ringGlow1 = 0.012 / (abs(r - 0.35) + 0.02) * (1.0 + 0.5 * sin(t * 3.0));
  float ringGlow2 = 0.015 / (abs(r - 0.75) + 0.03) * (0.8 + 0.6 * cos(a * 4.0 - t * 2.0));
  
  // Sweeping Targeting Reticle
  float sweep = clamp(1.0 - fract((a - t * 1.5) / 6.283185), 0.0, 1.0);
  sweep = pow(sweep, 8.0) * smoothstep(1.1, 0.2, r) * 0.8;
  
  // Color Themes
  vec3 baseTheme = palette(hueShift, vec3(0.1, 0.4, 0.85));
  vec3 accentTheme = palette(hueShift + 0.4, vec3(0.85, 0.3, 0.1));
  
  vec3 plasmaCol = mix(baseTheme, accentTheme, pulse);
  vec3 finalCol = mechaCol * h + (coreGlow + ringGlow1 + ringGlow2) * plasmaCol;
  finalCol += rim * baseTheme * 0.8 * h;
  finalCol += sweep * accentTheme;
  
  // Soft highlight compression & background clamp
  finalCol = finalCol / (1.0 + finalCol * 0.35);
  finalCol = max(finalCol, vec3(0.005));
  
  gl_FragColor = vec4(finalCol, 1.0);
}