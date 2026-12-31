/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Motorized concentric LED rings elevate and rotate independently, emitting segmented photon pulses around a dark core.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": -5.0, "MAX": 5.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int NUM_RINGS = 7;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapeAudio(uAudioLow);
  
  vec3 col = vec3(0.0);
  vec2 p = uv * uScale;
  float r = length(p);
  float theta = atan(p.y, p.x);
  
  for(int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i) + 1.0;
    float targetR = 0.2 * fi + uTiltAmp * sin(t + fi * 0.5);
    float ringDist = abs(r - targetR);
    
    float seg = floor((theta + 3.14159265) / (6.2831853 / uSegCount) + t * uChaseSpeed);
    float segHash = fract(sin(seg * 43.1 + fi * 12.3) * 43758.5453);
    
    float ringMask = smoothstep(0.02, 0.0, ringDist);
    float intensity = ringMask * segHash * (1.0 + bass * 1.5) * uGlow;
    
    vec3 ringCol = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.2, 0.8), segHash);
    col += ringCol * intensity;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
