/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

// Ironbow / Inferno thermography ramp
vec3 infernoRamp(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.05, 0.03, 0.25); // deep cobalt
  vec3 c1 = vec3(0.45, 0.08, 0.55); // violet
  vec3 c2 = vec3(0.85, 0.20, 0.30); // red-magenta
  vec3 c3 = vec3(0.98, 0.65, 0.10); // incandescent orange
  vec3 c4 = vec3(1.00, 1.00, 0.85); // white hot
  
  if (t < 0.25) return mix(c0, c1, t / 0.25);
  if (t < 0.50) return mix(c1, c2, (t - 0.25) / 0.25);
  if (t < 0.75) return mix(c2, c3, (t - 0.50) / 0.25);
  return mix(c3, c4, (t - 0.75) / 0.25);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  vec2 p = uv * uScale;
  
  // Rotated sine waves field with seamless time loop
  float w1 = sin(p.x * 1.5 + cos(tLoop) * 1.2 + sin(p.y * 1.2));
  float w2 = cos(p.y * 1.8 + sin(tLoop) * 1.2 - cos(p.x * 1.1));
  float w3 = sin(dot(p, vec2(1.2, 0.8)) + tLoop);
  
  float T = (w1 + w2 + w3) / 3.0 * 0.5 + 0.5;
  
  // Audio hotspot flash
  float lowKick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  T += lowKick * 0.28 * exp(-length(uv) * 2.5);
  T = clamp(T + uHeatBias, 0.0, 1.0);
  
  vec3 col = infernoRamp(T);
  
  // Isotherm contour lines
  float iso = abs(fract(T * 12.0) - 0.5) / max(fwidth(T * 12.0), 0.0001);
  float isoLine = smoothstep(1.5, 0.0, iso);
  col += vec3(0.9, 0.95, 1.0) * isoLine * uContourBoost;
  
  gl_FragColor = vec4(col, 1.0);
}
