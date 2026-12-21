/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Gielis Superformula geometric morph emblem.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float superformula(float theta, float m, float n1, float n2, float n3) {
  float a = 1.0, b = 1.0;
  float part1 = pow(abs(cos(m * theta / 4.0) / a), n2);
  float part2 = pow(abs(sin(m * theta / 4.0) / b), n3);
  float r = pow(part1 + part2, -1.0 / n1);
  return r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float theta = atan(uv.y, uv.x) + sin(tLoop) * 0.2;
  float r = length(uv) / (uScale * (1.0 + kick * 0.15));
  
  float m = floor(uLobes + 0.5);
  float n1 = 0.5 + abs(sin(tLoop)) * 1.5 * uMorph;
  float n2 = 1.0 + abs(cos(tLoop)) * 2.0;
  float n3 = n2;
  
  float sfR = superformula(theta, m, n1, n2, n3);
  float d = abs(r - sfR * 0.35);
  
  float rings = fract(r * uLayers - tLoop * 0.5);
  float ringEdge = smoothstep(0.08, 0.0, abs(rings - 0.5));
  
  float border = exp(-d * 18.0);
  vec3 colA = vec3(0.0, 0.9, 1.0);
  vec3 colB = vec3(0.7, 0.2, 1.0);
  vec3 baseCol = mix(colA, colB, sin(theta * 2.0 + tLoop) * 0.5 + 0.5);
  
  vec3 col = baseCol * (border * 2.0 + ringEdge * 0.6) * uGlow;
  col = col / (col + vec3(1.0));
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
