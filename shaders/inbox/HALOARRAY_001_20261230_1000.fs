/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A vertical rig of motorized LED halo rings tilts in sinusoidal phase cascades while crisp DMX-gated light segments chase rapidly around each suspended ellipse.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int NUM_RINGS = 7;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 accumCol = vec3(0.0);
  
  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i);
    float yCenter = (fi - 3.0) * 0.12 + sin(tLoop + fi * 0.8) * 0.04;
    float tilt = sin(tLoop * 1.5 + fi * 0.7) * uTiltAmp;
    
    vec2 pRing = uv - vec2(0.0, yCenter);
    pRing.y /= max(abs(tilt) + 0.12, 0.08);
    
    float ringRad = 0.38 + 0.02 * sin(fi * 2.0);
    float d = abs(length(pRing) - ringRad);
    
    float phi = atan(pRing.y, pRing.x);
    float segNorm = fract((phi / 6.2831853) * uSegCount + tLoop * uChaseSpeed * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0));
    float segGate = step(0.35, segNorm);
    
    float dmxPulse = pow(segNorm, 6.0) * (1.0 + kick * 2.0);
    float ringCore = 1.0 - smoothstep(0.002, 0.015, d);
    float ringGlow = exp(-d * 32.0) * uGlow;
    
    vec3 ringColor = mix(vec3(0.05, 0.45, 1.0), vec3(0.2, 0.95, 1.0), float(i) / 6.0);
    accumCol += (ringColor * ringCore * 2.0 + ringColor * ringGlow) * (segGate * 0.5 + dmxPulse * 1.5);
  }
  
  accumCol = accumCol / (1.0 + accumCol);
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
