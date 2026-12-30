/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-thin Chladni resonance filaments trace pure zero-amplitude nodal curves across pitch blackness, morphing gracefully between symmetric acoustic eigenmodes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioKick = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
  
  float n = uModeN + sin(tLoop) * 0.4;
  float m = uModeM + cos(tLoop * 0.8) * 0.4;
  float a = cos(tLoop * 0.5);
  float b = sin(tLoop * 0.5);
  
  float PI = 3.14159265;
  vec2 p = uv * PI;
  
  float f = a * sin(n * p.x) * sin(m * p.y) + b * sin(m * p.x) * sin(n * p.y);
  
  vec2 grad = vec2(
    a * n * cos(n * p.x) * sin(m * p.y) + b * m * cos(m * p.x) * sin(n * p.y),
    a * m * sin(n * p.x) * cos(m * p.y) + b * n * sin(m * p.x) * cos(n * p.y)
  );
  
  float dist = abs(f) / max(length(grad), 0.0001);
  float lineAA = fwidth(dist);
  float filament = 1.0 - smoothstep(0.0, max(lineAA * 2.0, uLineWidth), dist);
  float glow = exp(-dist * 28.0) * 0.8;
  
  vec3 col = vec3(0.1, 0.8, 1.0) * filament * (1.2 + audioKick * 2.0);
  col += vec3(0.05, 0.35, 0.9) * glow;
  
  col *= smoothstep(0.85, 0.75, length(uv));
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
