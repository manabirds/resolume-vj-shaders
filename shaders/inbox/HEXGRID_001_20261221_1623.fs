/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hex Grid Energy Pulse",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hexSDF(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 6.2831853);
  float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec2 r = vec2(1.0, 1.73205); 
  vec2 h = r * 0.5;
  vec2 p = uv * uScale;
  
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 gv = length(a) < length(b) ? a : b;
  vec2 id = p - gv;
  
  float d = 0.5 - hexSDF(gv);
  float edge = smoothstep(0.0, uEdgeWidth, abs(d));
  float edgeLine = 1.0 - edge;
  
  float distToCenter = length(id * 0.1);
  float wave = sin(distToCenter * 4.0 - t * 3.0) * 0.5 + 0.5;
  float waveDiag = sin((id.x + id.y) * 0.3 - t * 3.0) * 0.5 + 0.5;
  float activeWave = mix(wave, waveDiag, uWaveMode);
  
  vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.0, 0.8), activeWave);
  col *= edgeLine * (1.5 + audioPulse * 2.0);
  col += vec3(0.2, 0.5, 1.0) * (1.0 - smoothstep(0.0, 0.3, d)) * activeWave * 0.3;
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
