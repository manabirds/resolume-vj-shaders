/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Gielis Superformula Emblem Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.003, "MAX": 0.04 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float superFormula(float theta, float m, float n1, float n2, float n3, float a, float b) {
  float t1 = abs((1.0 / a) * cos(m * theta / 4.0));
  t1 = pow(t1, n2);
  float t2 = abs((1.0 / b) * sin(m * theta / 4.0));
  t2 = pow(t2, n3);
  float val = t1 + t2;
  return pow(max(val, 1e-5), -1.0 / n1);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float rTime = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(rTime), sin(rTime));
  
  float kick = shapeAudio(uAudioLow);
  float midPulse = shapeAudio(uAudioMid);
  float hiEdge = shapeAudio(uAudioHigh);
  
  float angle = atan(uv.y, uv.x) + tCirc.y * 0.4;
  float dist = length(uv) / max(uScale + kick * 0.15, 0.01);
  
  float m = floor(uLobes + 0.5);
  float n1 = uMorph + tCirc.x * 0.5 + midPulse * 0.8;
  float n2 = 1.0 + 0.5 * sin(rTime * 2.0);
  float n3 = n2;
  float rForm = superFormula(angle, m, n1, n2, n3, 1.0, 1.0);
  
  float d = dist - rForm * 0.38;
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 12; i++) {
    if (float(i) >= uLayers) break;
    float offset = float(i) * 0.06;
    float di = d - offset;
    float ringAa = abs(di) / max(fwidth(di), 1e-4);
    float lineInt = smoothstep(1.5, 0.0, ringAa);
    float glow = (uGlow + hiEdge * 0.008) / (abs(di) + 0.005);
    
    vec3 cPal = 0.5 + 0.5 * cos(6.28318 * (vec3(0.6, 0.8, 0.95) * float(i) / uLayers + rTime * 0.15 + vec3(0.0, 0.33, 0.67)));
    col += (lineInt * 1.5 + glow) * cPal;
  }
  
  // Subtle chromatic edge offset
  float dChroma = dist - (rForm * 0.38 + 0.015);
  col.r += 0.005 / (abs(dChroma) + 0.004);
  col.b += 0.008 / (abs(d - 0.01) + 0.004);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
