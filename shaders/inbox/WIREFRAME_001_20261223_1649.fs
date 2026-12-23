/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Retro wireframe mountain landscape [Layer3 / Blend: Add or Screen]",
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
  float horizon = -0.05;
  float dy = horizon - uv.y;

  vec3 col = vec3(0.0);
  if (dy > 0.002) {
    float depth = 1.0 / dy;
    float z = depth * 0.45;
    float scroll = mod(TIME * uSpeed, 8.0) * (4.0 / 8.0);
    z += scroll;

    float x = uv.x * depth * 0.6;
    float valley = smoothstep(0.3, 1.8, abs(x));
    float mtn = (sin(x * 1.5) * cos(z * 1.1) + sin(x * 3.2 + z * 0.8) * 0.5) * uMountainHeight * valley;
    mtn += shapeAudio(uAudioLow) * 0.4 * valley;

    vec2 gridP = vec2(x, z - mtn) * uGridDensity;
    vec2 gf = abs(fract(gridP - 0.5) - 0.5) / (fwidth(gridP) + 0.001);
    float lineMask = 1.0 - min(min(gf.x, gf.y), 1.0);

    float fog = clamp(1.0 / (1.0 + depth * 0.18), 0.0, 1.0);
    col = mix(vec3(0.05, 0.45, 1.0), vec3(0.8, 0.95, 1.0), lineMask) * lineMask * fog;
    col += vec3(0.2, 0.7, 1.0) * pow(lineMask, 2.0) * 1.5;
  }

  float hGlow = exp(-abs(uv.y - horizon) * 22.0) * uHorizonGlow;
  hGlow += shapeAudio(uAudioLow) * 0.8 * exp(-abs(uv.y - horizon) * 12.0);
  col += vec3(0.1, 0.55, 1.0) * hGlow;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = clamp(col, 0.0, 1.0);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
