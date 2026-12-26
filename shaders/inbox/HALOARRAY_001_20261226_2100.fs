/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["HaloArray", "Overlay"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A vertical stack of motorized LED kinetic halo rings pivots in synchronized choreography, executing rapid chasing color patterns that frame a central void.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8},
    {"NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0},
    {"NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 6.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;

  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 2.0 * PI;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = -3; i <= 3; i++) {
    float yOffset = float(i) * 0.18;
    vec2 p = uv - vec2(0.0, yOffset + sin(t + float(i)) * uTiltAmp);
    float r = length(p);
    float theta = atan(p.y, p.x);

    float seg = step(0.7, sin(theta * uSegCount - t * uChaseSpeed * float(i)));
    float ring = smoothstep(0.015, 0.0, abs(r - 0.35)) * seg;
    col += vec3(0.2, 0.9, 1.0) * ring * (1.0 + kick);
  }

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
