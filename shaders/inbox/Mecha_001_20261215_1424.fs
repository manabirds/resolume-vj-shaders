/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallicSpec", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reticleSweep", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdToothedGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float tooth = cos(a * teeth) * 0.035;
  return length(p) - (r + tooth);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  
  // Outer Gear Ring
  float gTeeth = floor(gearTeeth);
  float dGear1 = abs(sdToothedGear(uv, 0.65, gTeeth, t * 0.5)) - 0.05;
  // Inner Counter-Rotating Gear Ring
  float dGear2 = abs(sdToothedGear(uv, 0.45, gTeeth * 0.75, -t * 0.8)) - 0.04;
  float dGears = min(dGear1, dGear2);
  
  if (dGears < 0.0) {
    vec2 g = vec2(dFdx(dGears), dFdy(dGears));
    vec3 n = normalize(vec3(-g * 20.0, 1.0));
    vec3 lp = normalize(vec3(cos(t), sin(t), 0.8));
    float diff = max(dot(n, lp), 0.0);
    vec3 ref = reflect(-lp, n);
    float spec = pow(max(ref.z, 0.0), 24.0) * metallicSpec;
    
    vec3 metal = vec3(0.22, 0.25, 0.28);
    col = metal * (0.3 + 0.7 * diff) + vec3(0.85, 0.95, 1.0) * spec;
  }
  
  // Sweeping Laser Reticle
  if (reticleSweep > 0.05) {
    float sweepAngle = mod(a - t * 2.0, 6.2831853);
    float reticleRay = smoothstep(0.1, 0.0, sweepAngle) * smoothstep(0.8, 0.1, r);
    col += hsv2rgb(vec3(hueShift, 0.85, 1.0)) * reticleRay * 0.7 * reticleSweep;
  }
  
  // Plasma Energy Reactor Core
  float cRad = coreRadius * (1.0 + beat * 0.25);
  float dCore = length(uv) - cRad;
  vec3 coreColor = hsv2rgb(vec3(fract(hueShift + 0.05), 0.8, 1.0));
  if (dCore < 0.0) {
    float corePlasma = sin(r * 40.0 - t * 4.0) * 0.3 + 0.7;
    col = mix(col, vec3(1.0, 1.0, 1.0), 0.5) + coreColor * corePlasma;
  }
  col += coreColor * (0.02 / (abs(dCore) + 0.008)) * plasmaGlow * (1.0 + beat * 0.7);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
