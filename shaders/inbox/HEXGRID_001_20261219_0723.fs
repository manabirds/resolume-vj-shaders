/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec4 hexCoords(vec2 uv) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(uv, r) - h;
  vec2 b = mod(uv - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = uv - gv;
  return vec4(gv, id);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec4 h = hexCoords(uv * uScale);
  float d = hexDist(h.xy);
  float border = 0.5 - d;
  float edge = smoothstep(uEdgeWidth, 0.0, abs(border));
  
  float distOrigin = length(h.zw / uScale);
  float radialWave = sin(distOrigin * 8.0 - t * 2.0);
  float diagWave = sin((h.z + h.w) * 0.8 - t * 2.0);
  float wave = mix(radialWave, diagWave, uWaveMode);
  
  float audio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  float flash = smoothstep(0.7, 1.0, sin(dot(h.zw, vec2(12.7, 31.1)) + t)) * audio * 2.0;
  
  vec3 c1 = vec3(0.05, 0.9, 1.0);
  vec3 c2 = vec3(1.0, 0.1, 0.7);
  vec3 edgeCol = mix(c1, c2, sin(distOrigin * 3.0 + hueShift * 6.28) * 0.5 + 0.5);
  
  vec3 col = edgeCol * edge * (0.6 + 0.8 * wave + flash);
  col += vec3(0.3, 0.8, 1.0) * smoothstep(0.48, 0.5, border) * (0.1 + flash * 0.5);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
