/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Three decoupled radial oscilloscope ribbons orbit outside an inviolable pitch-black logo sanctuary, flexing independently into jagged treble teeth, silky mid swells, and broad bass lobes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.25, "MAX": 0.7 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 18.0 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);
  float midP = shapeAudio(uAudioMid);
  float hiP  = shapeAudio(uAudioHigh);
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  // Center logo sanctuary
  float safeGap = max(uCenterGap, 0.35);
  if (r < safeGap * 0.95) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  vec3 col = vec3(0.0);
  const int NUM_RINGS = 6;
  
  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i) / float(NUM_RINGS - 1);
    float baseR = safeGap + fi * 0.16;
    
    // Band decoupling: inner = bass, mid = mid, outer = treble
    float bandAmp = mix(kick * 1.8, hiP * 2.2, fi);
    float harmonicMod = uHarmonic * (1.0 + fi * 0.8);
    float phase = tLoop * (fi > 0.5 ? 2.0 : -1.5) + fi * 1.57;
    
    float wave = sin(theta * harmonicMod + phase) * (uWaveAmp + bandAmp * 0.035);
    float rTarget = baseR + wave;
    
    float dLine = abs(r - rTarget);
    float fw = max(fwidth(dLine), 0.0006);
    float wire = smoothstep(0.0025 + fw, 0.0025 - fw, dLine);
    float halo = exp(-dLine * 75.0) * uGlow;
    
    // White hot core, Cyan ribbon, Outer violet harmonic echoes
    vec3 cRing = mix(vec3(0.0, 0.85, 1.0), vec3(0.7, 0.15, 1.0), fi);
    col += (wire * vec3(1.0) * 1.6 + halo * cRing * 1.2);
  }
  
  // Black floor cut & Alpha output
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
