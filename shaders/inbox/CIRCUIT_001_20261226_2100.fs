/*{ "ISFVSN": "2.0", "DESCRIPTION": "A symmetrical procedural PCB circuit trace network maps out angular pathways across the canvas while bright green data pulses race along copper tracks. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  vec2 st = abs(uv) * uTraceDensity;
  vec2 grid = fract(st) - 0.5;
  vec2 cell = floor(st);
  float cellHash = fract(sin(dot(cell, vec2(12.9898, 78.233))) * 43758.5453);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float aLow = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  float d = min(abs(grid.x), abs(grid.y));
  float lineW = max(fwidth(d), 0.01);
  float trace = smoothstep(lineW * 2.0, 0.0, d);
  float packet = step(0.8, sin(cellHash * 6.28 + t * uPacketRate));
  vec3 traceColor = mix(vec3(0.0, 0.8, 0.4), vec3(1.0, 1.0, 1.0), packet);
  vec3 col = traceColor * trace * uGlow * (1.0 + aLow * 1.5);
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
  gl_FragColor = vec4(col * alpha, alpha);
}
