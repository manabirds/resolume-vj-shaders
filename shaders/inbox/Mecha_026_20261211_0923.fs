/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core with 2.5D lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metalSpecular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "laserAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.2831853 },
    { "NAME": "energyPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mapGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float d = length(p);
  float tooth = sin(a * teeth) * 0.035;
  return abs(d - r + tooth) - 0.02;
}

float getReactorSDF(vec2 p, float t) {
  float d = 1e5;
  d = min(d, mapGear(p, 0.75, gearComplexity, t * 1.0));
  d = min(d, mapGear(p, 0.55, gearComplexity * 0.75, -t * 1.5));
  d = min(d, abs(length(p) - 0.35) - 0.015);
  float a = atan(p.y, p.x) + t * 2.0;
  float blades = abs(sin(a * 6.0)) * 0.05;
  d = min(d, max(abs(length(p) - 0.22) - 0.03, blades - 0.02));
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * energyPulse + audioBass * 0.4;
  
  float d = getReactorSDF(uv, t);
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    getReactorSDF(uv + eps.xy, t) - getReactorSDF(uv - eps.xy, t),
    getReactorSDF(uv + eps.yx, t) - getReactorSDF(uv - eps.yx, t),
    0.04
  ));
  
  vec3 lp = vec3(cos(t + laserAngle) * 0.6, sin(t + laserAngle) * 0.6, 0.45);
  vec3 ld = normalize(lp - vec3(uv, 0.0));
  vec3 vd = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(ld + vd);
  
  float diff = max(dot(n, ld), 0.0);
  float spec = pow(max(dot(n, h), 0.0), 32.0) * metalSpecular;
  float rim = pow(1.0 - max(dot(n, vd), 0.0), 2.0);
  
  vec3 baseMetal = vec3(0.12, 0.16, 0.22);
  vec3 neonColor = hsv2rgb(vec3(fract(0.55 + hueShift), 0.85, 1.0));
  vec3 coreColor = hsv2rgb(vec3(fract(0.08 + hueShift), 0.9, 1.0));
  
  float shape = smoothstep(0.015, -0.005, d);
  vec3 col = baseMetal * diff + vec3(spec);
  col += neonColor * rim * 1.5;
  col *= shape;
  
  float r = length(uv);
  float core = smoothstep(0.2, 0.0, r) * (1.2 + beat * 1.5) * coreGlow;
  col += coreColor * core;
  col += neonColor * (0.015 / (abs(d) + 0.008)) * 0.4 * coreGlow;
  
  float reticle = smoothstep(0.005, 0.0, abs(abs(uv.x) - 0.7)) * step(abs(uv.y), 0.08);
  reticle += smoothstep(0.005, 0.0, abs(abs(uv.y) - 0.7)) * step(abs(uv.x), 0.08);
  col += neonColor * reticle * 0.7;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
