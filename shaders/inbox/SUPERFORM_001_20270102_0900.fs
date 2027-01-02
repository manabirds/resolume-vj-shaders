/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric luminous contours derived from the Gielis superformula morph seamlessly between crystalline stars and organic blossoms in the center of a pitch-black frame.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float gielisR(float theta, float m, float n1, float n2, float n3, float a, float b) {
  float t1 = abs(cos(m * theta / 4.0) / max(a, 0.001));
  t1 = pow(t1, n2);
  float t2 = abs(sin(m * theta / 4.0) / max(b, 0.001));
  t2 = pow(t2, n3);
  float val = pow(t1 + t2, -1.0 / max(n1, 0.001));
  return clamp(val, 0.01, 4.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  float highKick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) + pow(clamp(audioHigh, 0.0, 1.0), 2.5);
  
  // Continuous seamless morphing parameters
  float n1 = 0.5 + 0.5 * (1.2 + 0.8 * sin(t));
  float n2 = 1.0 + 0.6 * cos(t * 1.5) * uMorph;
  float n3 = 1.0 + 0.6 * sin(t * 1.5) * uMorph;
  float m = floor(uLobes + 0.5);
  
  float rGielis = gielisR(phi + t * 0.15, m, n1, n2, n3, 1.0, 1.0);
  float dMetric = (r * uScale) / max(rGielis, 0.05);
  dMetric *= (1.0 - lowKick * 0.15);
  
  // Concentric contour rings
  float rings = dMetric * uLayers;
  float fracD = abs(fract(rings) - 0.5);
  float fw = max(fwidth(rings), 0.001);
  float contour = smoothstep(fw * 1.8, 0.0, fracD) + exp(-fracD * 8.0) * 0.4;
  
  // Electric ice-blue to violet cosine gradient
  vec3 colGrad = 0.5 + 0.5 * cos(vec3(0.0, 0.55, 0.95) * 6.28318 + dMetric * 3.0 + t);
  vec3 col = colGrad * contour * (uGlow + highKick * 1.6);
  
  // Central emblem boundary fade
  col *= smoothstep(0.04, 0.12, r);
  col *= smoothstep(0.95, 0.55, r * uScale);
  
  // Anti-whiteout tonemap & black-floor cut
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
