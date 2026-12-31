/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested concentric outlines traced by the Gielis superformula bloom smoothly at the center of an empty dark canvas, continuously morphing between sharp geometric stars and rounded organic lobes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.8 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float gielisR(float th, float m, float n1, float n2, float n3) {
  float t1 = abs(cos(m * th * 0.25));
  float t2 = abs(sin(m * th * 0.25));
  return pow(pow(t1, n2) + pow(t2, n3), -1.0 / max(n1, 0.01));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float th = atan(uv.y, uv.x);

  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bLow = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float bMid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  float morphAnim = sin(tLoop) * 0.5 + 0.5;
  float morph = mix(uMorph, morphAnim, 0.5);
  float n1 = mix(0.4, 2.5, morph) + bLow * 0.6;
  float n2 = mix(1.0, 4.0, 1.0 - morph);
  float n3 = n2;

  float gR = gielisR(th + tLoop * 0.2, uLobes, n1, n2, n3);
  float normR = r / max(gR, 0.01);

  float rings = normR * uLayers - tLoop * 1.5;
  float fr = abs(fract(rings) - 0.5);
  float dNorm = fr / max(fwidth(rings), 0.002);
  float ringLine = smoothstep(1.5, 0.0, dNorm);

  vec3 colGrad = 0.5 + 0.5 * cos(vec3(0.05, 0.45, 0.85) * 6.283 + normR * 2.0 + hueShift * 6.283);
  float coreGlow = exp(-normR * 2.5) * (0.8 + bMid * 1.2);
  vec3 col = (colGrad * ringLine * 1.8 + colGrad * coreGlow) * uGlow;

  col *= smoothstep(1.2, 0.85, r);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
