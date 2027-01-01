/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp faceted diamond nodes bloom outward from the golden-angle Vogel lattice across pitch blackness, woven visually into sweeping parastichy spirals by traveling harmonic twinkle ripples.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 13.0, "MIN": 5.0, "MAX": 34.0 },
    { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 21.0, "MIN": 8.0, "MAX": 55.0 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.02, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv) / uScale;
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.4;
  
  float spiral1 = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t * 2.0);
  float spiral2 = sin(-uArmB * theta + uArmA * log(max(r, 1e-3)) + t * 1.5);
  
  float diamond = max(abs(spiral1), abs(spiral2));
  float nodeMask = smoothstep(1.0 - uNodeSize * 0.6, 1.0, 1.0 - diamond);
  float coreSharp = abs(diamond - 0.05) / max(fwidth(diamond), 1e-4);
  float nodeGrid = (1.0 / (coreSharp * 0.15 + 1.0)) * nodeMask;
  
  vec3 coreColor = mix(vec3(0.1, 0.8, 1.0), vec3(0.7, 0.2, 1.0), r * 1.8);
  coreColor = mix(vec3(0.9, 0.98, 1.0), coreColor, clamp(r * 2.5, 0.0, 1.0));
  
  float centerMask = smoothstep(uCenterGap, uCenterGap + 0.06, r);
  float pulse = 1.0 + kick * 1.5;
  vec3 col = coreColor * nodeGrid * uGlow * pulse * centerMask;
  
  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  float alphaCut = smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col * alphaCut, alpha * alphaCut);
}
