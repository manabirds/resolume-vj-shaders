/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Concentric polar frequency rings modulate their amplitude dynamically while rotating around a protected pitch-black center logo zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  const int NUM_RINGS = 6;
  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i);
    float r0 = 0.5 + fi * 0.12;
    float amp = uWaveAmp + (fi < 2.0 ? aLow : (fi < 4.0 ? aMid : aHigh)) * 0.2;
    float wave = r0 + amp * sin(uHarmonic * theta + t * (1.0 + fi * 0.2));
    float d = abs(r - wave);
    float intensity = 0.004 / (d + 0.002);
    
    vec3 ringCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.2, 0.9), fi / 5.0);
    col += ringCol * intensity * uGlow;
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col = (1.0 - exp(-col * 1.3));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
