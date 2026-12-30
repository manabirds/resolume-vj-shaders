/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A pristine isometric vector mesh oscillates with traveling acoustic ripples, forming stark glowing crests and deep silent valleys against a vast void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);
  vec2 p = rot45 * uv * uScale;
  
  float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float amp = uAmplitude * (1.0 + audioMid * 1.5);
  
  float wave = sin(p.x * 1.5 + t) * cos(p.y * 1.5 - t) * amp;
  vec2 grid = abs(fract(p + wave) - 0.5);
  float line = min(grid.x, grid.y);
  
  float f = line / max(fwidth(line), 0.0001);
  float intensity = smoothstep(uNodeSize, 0.0, f);
  
  vec3 col = vec3(0.0, 0.75, 1.0) * intensity;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  col = col / (1.0 + col);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
