/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial electric plasma arc ball with audio-reactive sparks.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProg * 6.2831853;
  float highAmp = shapeAudio(max(uAudioHigh, audioHigh));
  
  vec3 col = vec3(0.0);
  float core = 0.015 / (r * r + 0.002);
  col += vec3(0.6, 0.8, 1.0) * core * (0.8 + 1.2 * highAmp);
  
  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) continue;
    float seed = float(i) * 1.618033;
    float baseAngle = seed * 6.2831853 / 10.0;
    float wiggle = sin(r * 22.0 - tLoop * 3.0 + seed * 5.0) * cos(r * 11.0 + tLoop * 2.0);
    wiggle *= uTurbulence * 0.25 * (1.0 + 1.5 * highAmp);
    
    float arcAngle = baseAngle + wiggle + sin(tLoop + seed) * 0.2;
    float dAngle = abs(atan(sin(th - arcAngle), cos(th - arcAngle)));
    float dist = dAngle * r;
    
    float intensity = (0.0018 + 0.0012 * highAmp) / (dist * dist + 0.0003);
    float reach = smoothstep(uRadius, 0.04, r);
    
    vec3 arcCol = mix(vec3(0.1, 0.7, 1.0), vec3(0.7, 0.2, 1.0), sin(seed * 3.0 + tLoop) * 0.5 + 0.5);
    col += arcCol * intensity * reach;
  }
  
  col *= smoothstep(uRadius + 0.05, uRadius * 0.6, r);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
