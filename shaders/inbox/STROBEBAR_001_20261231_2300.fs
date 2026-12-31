/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetric tier of high-intensity architectural blinder fixtures fires rapid rhythmic bursts down the vertical axis.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.45 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int NUM_BARS = 8;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapeAudio(uAudioLow);
  float high = shapeAudio(uAudioHigh);
  
  vec3 col = vec3(0.0);
  vec2 p = uv * uScale;
  p.x = abs(p.x);
  
  for(int i = 0; i < NUM_BARS; i++) {
    float fi = float(i) - 3.5;
    float yPos = fi * 0.35 + sin(t + fi * 0.2) * 0.1;
    
    vec2 bp = p - vec2(0.5, yPos);
    float c = cos(uBarAngle), s = sin(uBarAngle);
    bp = mat2(c, -s, s, c) * bp;
    
    float dX = abs(bp.x);
    float dY = abs(bp.y);
    
    float cell = floor(bp.x * uDotDensity + t * 4.0);
    float hash = fract(sin(cell * 12.9898) * 43758.5453);
    float strobe = step(hash, uStrobeDuty + high * 0.5);
    
    float barMask = step(dX, 0.8) * step(dY, 0.04);
    float intensity = barMask * strobe * (1.0 + bass * 2.0);
    
    vec3 barCol = mix(vec3(0.1, 0.5, 1.0), vec3(1.0, 1.0, 0.9), strobe);
    col += barCol * intensity * uGlow;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
