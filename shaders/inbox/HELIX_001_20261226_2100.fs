/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["Helix", "Overlay"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing double-helix strand structure twists upward in a vertical column, connected by luminous energy bridges that pulse sequentially along the main axis.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5},
    {"NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0},
    {"NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 2.0 * PI;

  vec2 p = uv;
  float y1 = sin(p.y * uTwist + t);
  float y2 = -y1;
  float depth1 = cos(p.y * uTwist + t);

  float d1 = abs(p.x - y1 * 0.3);
  float d2 = abs(p.x - y2 * 0.3);

  float rungs = step(0.85, abs(fract(p.y * uRungFreq * 0.1 + t * 0.5) - 0.5) * 2.0) * step(abs(p.x), 0.3);

  vec3 col = vec3(0.0);
  float kick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  col += vec3(0.1, 0.9, 1.0) * (uGlow / d1) * (1.0 + depth1 * 0.5);
  col += vec3(0.9, 0.2, 0.8) * (uGlow / d2) * (1.0 - depth1 * 0.5);
  col += vec3(1.0, 1.0, 1.0) * rungs * (1.5 + kick);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
