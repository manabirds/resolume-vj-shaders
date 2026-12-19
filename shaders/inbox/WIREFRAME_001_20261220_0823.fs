/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Perspective Wireframe Mountains",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float getElevation(vec2 p) {
  float valley = smoothstep(0.4, 2.5, abs(p.x));
  float wave = sin(p.x * 2.5) * cos(p.y * 1.5) + 0.5 * sin(p.x * 5.0 + p.y * 2.0);
  return abs(wave) * valley * uMountainHeight;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float horizonY = 0.05;
  vec3 col = vec3(0.0);

  float distToHorizon = horizonY - uv.y;
  float horizonMask = smoothstep(0.0, 0.02, distToHorizon);

  if (distToHorizon > 0.001) {
    float z = 1.0 / distToHorizon;
    float cycle = mod(TIME * uSpeed, 8.0);
    vec2 p = vec2(uv.x * z, z + cycle * 3.0);
    
    float h = getElevation(p);
    p.y += h * 2.0;
    
    vec2 g = abs(fract(p * uGridDensity * 0.4) - 0.5);
    vec2 fw = fwidth(p * uGridDensity * 0.4);
    vec2 line = smoothstep(fw * 1.5, vec2(0.0), g);
    float gridFactor = max(line.x, line.y);
    
    float fog = exp(-z * 0.08);
    float pulse = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 1.5;
    vec3 gridCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 1.0, 1.0), line.x * line.y);
    gridCol = hsv2rgb(vec3(fract(0.55 + hueShift), 0.8, 1.0));
    
    col = gridCol * gridFactor * fog * (1.0 + pulse);
  }

  float glow = exp(-abs(distToHorizon) * 18.0) * uHorizonGlow;
  vec3 hGlowCol = hsv2rgb(vec3(fract(0.58 + hueShift), 0.75, 1.0));
  col += hGlowCol * glow * 0.7;

  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
