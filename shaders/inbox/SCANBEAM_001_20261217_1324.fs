/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 accum = vec3(0.0);
  float count = floor(uBeamCount);
  float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  
  for(float i = 0.0; i < 16.0; i++) {
    if (i >= count) break;
    float idx = i / max(count - 1.0, 1.0) - 0.5;
    float angle = idx * uSpread + sin(t + i * 1.05) * 0.3;
    vec2 dir = vec2(sin(angle), cos(angle));
    vec2 origin = vec2(sin(t * 0.7 + i) * 0.2, -0.6);
    vec2 p = uv - origin;
    float d = abs(dot(p, vec2(-dir.y, dir.x)));
    float beam = exp(-d * (uSharpness + bass * 15.0));
    
    vec3 beamCol = vec3(0.1, 0.8, 1.0);
    if (mod(i, 2.0) > 0.5) beamCol = vec3(1.0, 0.15, 0.6);
    accum += beamCol * beam * smoothstep(1.5, 0.0, d);
  }
  
  accum *= (1.0 + bass * 1.5);
  accum = (accum * (2.51 * accum + 0.03)) / (accum * (2.43 * accum + 0.59) + 0.14);
  float luma = max(accum.r, max(accum.g, accum.b));
  accum *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accum, alpha);
}
