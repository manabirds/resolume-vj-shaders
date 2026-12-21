/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric circles and rotating grid laser moire pattern.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioFFT + audioBass * 0.8, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p1 = uv - vec2(cos(tLoop) * uOffset * 0.5, sin(tLoop) * uOffset * 0.5);
  float r1 = length(p1) * uDensity;
  float wave1 = sin(r1 - tLoop * 3.0);
  
  float angle = tLoop * 0.5;
  mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
  vec2 p2 = rot * uv;
  float wave2 = sin(p2.x * uDensity * 0.85);
  
  float pattern = wave1 * wave2;
  float laser = exp(-abs(pattern) * (uSharpness + audioKick * 10.0));
  
  vec3 colA = vec3(0.0, 0.9, 1.0);
  vec3 colB = vec3(0.9, 0.1, 0.8);
  vec3 beamCol = mix(colA, colB, sin(r1 * 0.1 + hueShift * 6.28318) * 0.5 + 0.5);
  
  vec3 col = beamCol * laser * 1.5;
  col = col / (col + vec3(1.0));
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
