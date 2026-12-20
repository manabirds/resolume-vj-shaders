/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Retro Perspective Terrain Wireframe [Layer3 / Blend: Add or Screen]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float horizonY = 0.08;
  float kick = shapeAudio(uAudioLow);

  vec3 col = vec3(0.0);
  float dHorizon = abs(uv.y - horizonY);
  col += vec3(0.1, 0.7, 1.0) * (0.015 * uHorizonGlow) / max(dHorizon, 0.002) * (1.0 + kick);

  if (uv.y < horizonY) {
    float depth = max(horizonY - uv.y, 0.001);
    vec2 p = vec2(uv.x, 1.0) / depth;
    float scroll = mod(TIME * uSpeed, 8.0) * 1.5;
    p.y += scroll;

    float sideValley = smoothstep(0.4, 2.8, abs(p.x));
    float elev = (sin(p.x * 0.8) * cos(p.y * 0.4) * 0.6 + sin(p.x * 2.2) * 0.3) * uMountainHeight * sideValley;
    vec2 gridP = (p + vec2(0.0, elev * 1.5)) * uGridDensity;

    vec2 g = abs(fract(gridP) - 0.5);
    vec2 f = fwidth(gridP);
    vec2 lineAA = smoothstep(f * 1.5, vec2(0.0), g);
    float gridLine = max(lineAA.x, lineAA.y);

    float fog = smoothstep(0.0, 0.55, depth);
    vec3 gridCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.95, 1.0), lineAA.x * lineAA.y);
    col += gridCol * gridLine * fog * (1.0 + kick * 1.3);
  }

  float vig = smoothstep(1.3, 0.6, abs(uv.x));
  col *= vig;
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
