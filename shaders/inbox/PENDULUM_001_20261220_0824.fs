/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic Pendulum Orbs",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float distSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec3 col = vec3(0.0);

  float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  float audioBoost = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 1.5;

  for (int i = 0; i < 20; i++) {
    if (float(i) >= uOrbCount) break;
    
    float fi = float(i);
    float freq = 1.0 + fi * uDetune;
    float angle = sin(t * freq) * 0.75;
    
    float len = 0.35 + fi * 0.025;
    vec2 pivot = vec2((fi - uOrbCount * 0.5) * 0.04, 0.45);
    vec2 bob = pivot + vec2(sin(angle) * len, -cos(angle) * len);
    
    float threadD = distSegment(uv, pivot, bob);
    float thread = smoothstep(0.002, 0.0, threadD) * 0.4;
    
    float orbD = length(uv - bob);
    float orb = smoothstep(uOrbSize, 0.0, orbD);
    float glow = exp(-orbD * 35.0) * 0.7;
    
    vec3 orbCol = hsv2rgb(vec3(fract(0.55 + fi * 0.03 + hueShift), 0.8, 1.0));
    col += (orbCol * orb + vec3(glow) * orbCol + vec3(thread) * 0.6) * (1.0 + audioBoost);
  }

  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
