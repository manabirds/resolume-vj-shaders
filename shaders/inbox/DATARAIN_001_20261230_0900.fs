/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Columns of micro-procedural glyph fragments cascade vertically at asynchronous speeds, blazing with hot phosphor leading edges that dissolve into delicate trailing pixel dust.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 grid = vec2(uColumns, uColumns * (RENDERSIZE.y / RENDERSIZE.x));
  vec2 st = uv * grid;
  
  float colId = floor(st.x + grid.x * 0.5);
  float speed = 1.0 + hash12(vec2(colId, 1.0)) * 2.0;
  
  float yPos = st.y - t * speed * 3.0;
  float cellId = floor(yPos);
  float cellFrac = fract(yPos);
  
  float rnd = hash12(vec2(colId, cellId));
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float trail = smoothstep(uTailLength, 0.0, cellFrac);
  float head = step(0.9, cellFrac);
  
  float bright = (trail + head * 2.0) * step(1.0 - uDensity, rnd);
  bright *= (1.0 + audioHigh * 2.0);
  
  vec3 col = mix(vec3(0.0, 0.6, 0.3), vec3(0.7, 1.0, 0.9), head) * bright;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  col = col / (1.0 + col);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
