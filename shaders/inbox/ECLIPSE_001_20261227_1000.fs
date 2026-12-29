/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A pitch-black gravitational shadow bends incandescent accretion ribbons asymmetrically into a double-arched lensing halo, hurling fine glowing corona filaments into wide surrounding darkness.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow + 0.3 * audioBass, 0.0, 1.0), 2.5);
  
  // Event horizon strictly pure pitch black
  float horizonMask = smoothstep(uRadius, uRadius + 0.02, r);
  
  // Gravitational swirl and relativistic Doppler shear
  float swirl = theta + uSwirl / max(r, 0.05) - t;
  float doppler = 0.5 + 0.5 * sin(theta + 0.35); // Relativistic beaming asymmetry
  
  // Multi-frequency plasma filaments
  float filaments = sin(swirl * 6.0) * sin(swirl * 14.0 + r * 18.0);
  filaments = filaments * 0.5 + 0.5;
  
  // Corona exponential flare falloff
  float coronaFalloff = exp(-abs(r - uRadius) * (uCorona - kick * 2.5));
  
  vec3 colCyan = vec3(0.1, 0.85, 1.0);
  vec3 colGold = vec3(1.0, 0.65, 0.15);
  vec3 colWhite = vec3(1.0, 0.95, 0.9);
  
  vec3 plasmaCol = mix(colCyan, colGold, doppler);
  plasmaCol = mix(plasmaCol, colWhite, filaments * coronaFalloff);
  
  vec3 col = plasmaCol * coronaFalloff * (0.8 + 1.5 * filaments) * (1.0 + kick * 2.0);
  col *= horizonMask;
  
  // Black-floor clipping & Tonemapping
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
