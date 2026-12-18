/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Radial Plasma Ball with Jagged Electric Arcs for Layer 3 Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float audioSpark = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.0 + (audioHigh * 0.8);
  vec3 accum = vec3(0.0);
  
  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) break;
    float fi = float(i);
    float baseAngle = (fi / uArcCount) * 6.2831853;
    
    // Lightning jagged jitter
    float jitter = sin(r * 25.0 - t * 6.0 + fi * 2.0) * 0.12 * uTurbulence;
    jitter += cos(r * 50.0 + t * 9.0) * 0.05 * uTurbulence;
    
    float arcDist = abs(sin(a - baseAngle + jitter) * r);
    float intensity = (0.0035 / (arcDist + 0.002)) * (1.0 + audioSpark);
    
    vec3 arcCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.85, 0.2, 1.0), sin(fi + t) * 0.5 + 0.5);
    accum += arcCol * intensity;
  }
  
  // Central core electrode
  float core = 0.02 / (abs(r - 0.08) + 0.015);
  accum += vec3(1.0, 0.9, 1.0) * core;
  
  // Outer globe sphere boundary falloff
  accum *= smoothstep(uRadius, uRadius * 0.3, r);
  
  float luma = max(accum.r, max(accum.g, accum.b));
  accum *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accum.r, max(accum.g, accum.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accum, alpha);
}
