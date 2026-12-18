/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0) * t + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float ribX = fract(uv.x * uRibs) - 0.5;
  float normalX = ribX * 2.0;
  float glassOffset = normalX * uRefraction;
  
  float progress = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  vec2 circ = vec2(cos(progress), sin(progress));
  
  vec2 samplePos = uv + vec2(glassOffset, 0.0);
  float flow = sin(samplePos.y * 4.0 + circ.x * 2.0) + cos(samplePos.x * 3.0 + circ.y * 2.0);
  flow += (uAudioMid + audioMed) * 0.5;
  
  vec3 col = palette(flow * uIridescence);
  col += vec3(pow(abs(normalX), 4.0)) * 0.4; // Specular highlight
  
  gl_FragColor = vec4(col, 1.0);
}
