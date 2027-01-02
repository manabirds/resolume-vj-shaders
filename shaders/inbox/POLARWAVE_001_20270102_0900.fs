/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Three concentric polar oscilloscope rings ripple with independent low, mid, and high-frequency standing waves around a clean pitch-black center logo sanctuary.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.65 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int NUM_RINGS = 6;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  // Audio bands non-linear mapping
  float kickBass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  float kickMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + pow(clamp(audioMed, 0.0, 1.0), 2.5);
  float kickHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) + pow(clamp(audioHigh, 0.0, 1.0), 2.5);
  
  vec3 accumCol = vec3(0.0);
  
  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i);
    float r0 = uCenterGap + fi * 0.075;
    
    // Distribute low/mid/high frequency bands to nested rings
    float harmonic = uHarmonic * (1.0 + fi * 0.25);
    float amp = uWaveAmp * (0.8 + fi * 0.2);
    float bandBoost = (i < 2) ? kickBass : ((i < 4) ? kickMid : kickHigh);
    
    float standingWave = sin(harmonic * theta + t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) + fi * 1.5);
    float targetR = r0 + amp * (1.0 + bandBoost * 2.5) * standingWave;
    
    float dist = abs(r - targetR);
    float fw = max(fwidth(dist), 0.0008);
    float sharpLine = smoothstep(fw * 1.6, 0.0, dist);
    float haloGlow = exp(-dist * 42.0) * 0.65;
    
    // Color gradients: white-hot center to electric cyan and violet
    vec3 ringCol = mix(vec3(0.0, 0.88, 1.0), vec3(0.65, 0.2, 1.0), fi / float(NUM_RINGS - 1));
    ringCol = mix(ringCol, vec3(1.0, 1.0, 1.0), sharpLine * 0.85);
    
    accumCol += ringCol * (sharpLine + haloGlow) * (1.0 + bandBoost * 1.8);
  }
  
  accumCol *= uGlow;
  
  // Strict pitch-black center logo sanctuary mask
  accumCol *= smoothstep(uCenterGap - 0.04, uCenterGap + 0.01, r);
  
  accumCol = accumCol / (1.0 + accumCol);
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
