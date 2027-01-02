/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Complex acoustic nodal patterns form intricate glowing filaments of sand-like light along mathematical plate resonance zero-crossings.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale * 2.0;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioMod = pow(clamp(uAudioSub + audioBass, 0.0, 1.0), 2.5);

  float n = uModeN + floor(audioMod * 2.0);
  float m = uModeM;
  
  float pi = 3.14159265;
  float f = sin(n * pi * uv.x * 0.25 + t) * sin(m * pi * uv.y * 0.25) + 
            sin(m * pi * uv.x * 0.25) * sin(n * pi * uv.y * 0.25 + t);
            
  vec2 grad = vec2(dFdx(f), dFdx(f)); // approximate gradient
  float val = abs(f) / max(length(grad), 0.0001);
  
  float line = smoothstep(uLineWidth, 0.0, val);
  vec3 col = vec3(0.05, 0.8, 1.0) * line * (1.0 + audioMod * 1.5);
  col += vec3(0.9, 0.4, 1.0) * smoothstep(uLineWidth * 2.0, 0.0, val) * 0.5;

  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum);
  gl_FragColor = vec4(col, alpha);
}
