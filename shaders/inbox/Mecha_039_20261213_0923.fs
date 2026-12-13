/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Sci-Fi Mecha Reactor Core Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "plasmaIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.2, 0.65, 0.95, 1.0] },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.05, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.015, 0.02, 0.035);
  
  // Gear 1: Outer toothed ring counter-clockwise
  float a1 = a + t * 0.5;
  float teeth1 = sin(a1 * gearTeeth * 1.5) * 0.035;
  float ring1 = smoothstep(0.01, 0.0, abs(r - (0.42 + teeth1)) - 0.02);
  
  // Gear 2: Middle turbine blades clockwise
  float a2 = a - t * 0.75;
  float blades = abs(sin(a2 * 8.0)) * 0.04;
  float ring2 = smoothstep(0.01, 0.0, abs(r - (0.3 + blades)) - 0.015);
  
  // Gear 3: Inner cog
  float a3 = a + t * 1.0;
  float teeth3 = sin(a3 * gearTeeth) * 0.025;
  float ring3 = smoothstep(0.008, 0.0, abs(r - (0.19 + teeth3)) - 0.012);
  
  // 2.5D SDF Normal illumination on metallic rings
  vec2 lightPos = vec2(cos(t * 1.25), sin(t * 1.25)) * 0.35;
  vec2 toL = normalize(lightPos - uv);
  float spec = pow(clamp(dot(normalize(uv), toL), 0.0, 1.0), 16.0);
  
  vec3 mechTone = metalColor.rgb * (ring1 * 0.8 + ring2 * 0.95 + ring3 * 1.1);
  mechTone += vec3(1.0) * spec * (ring1 + ring2 + ring3) * 0.6;
  
  // Plasma Energy Core
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.5);
  float coreRadius = 0.09 + beatPulse * 0.03;
  float coreDist = length(uv);
  float coreMask = smoothstep(coreRadius, coreRadius * 0.2, coreDist);
  float coreAura = exp(-coreDist * 9.0) * coreGlow * plasmaIntensity;
  
  vec3 pCol = plasmaColor.rgb * (coreMask * 1.5 + coreAura);
  pCol += vec3(1.0, 0.9, 0.7) * smoothstep(0.04, 0.0, coreDist);
  
  // HUD Reticle ticks
  float ticks = smoothstep(0.015, 0.0, abs(sin(a * 24.0)) * 0.02) * smoothstep(0.46, 0.45, r) * smoothstep(0.43, 0.44, r);
  
  col += mechTone + pCol + metalColor.rgb * ticks * 0.7;
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col, 1.0);
}
