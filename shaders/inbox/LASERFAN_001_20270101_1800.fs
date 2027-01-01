/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Symmetric upward laser beam fans project radiant light cones from bottom-edge emitters across deep blackness. [Layer3 / Blend: Add or Screen]",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
    {"NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0},
    {"NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5},
    {"NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 p = vec2(abs(uv.x), uv.y + 0.5);
  float theta = atan(p.x, p.y);
  
  float audioMod = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioHigh;
  float fan = sin(theta * uBeamDensity + t * 2.0) * 0.5 + 0.5;
  fan = pow(fan, 4.0) * smoothstep(uFanSpread, 0.0, theta);
  
  vec3 col = vec3(0.1, 0.9, 0.5) * fan * (1.5 + audioMod * 2.0);
  col += vec3(0.2, 0.7, 1.0) * pow(fan, 2.0);
  col += vec3(1.0) * smoothstep(0.05, 0.0, abs(theta - 0.2 * sin(t)));
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
