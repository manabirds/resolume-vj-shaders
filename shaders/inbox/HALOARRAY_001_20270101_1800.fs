/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A vertical column of motorized kinetic LED rings articulates synchronized wave patterns around a protected central viewport.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": -5.0, "MAX": 5.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float t = mod(TIME * speed, 8.0) * 0.78539816;
  
  float bass = shapeAudio(uAudioLow);
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 7; i++) {
    float yOffset = (float(i) - 3.0) * 0.15;
    vec2 ringUv = uv - vec2(0.0, yOffset);
    ringUv.y /= (1.0 + uTiltAmp * sin(t + float(i)));
    
    float r = length(ringUv);
    float theta = atan(ringUv.y, ringUv.x);
    float ringRadius = 0.35 + bass * 0.05;
    
    float d = abs(r - ringRadius);
    float segId = floor((theta / 6.2831853 + 0.5) * uSegCount);
    float segHash = fract(sin(segId * 12.9898 + float(i)) * 43758.5453);
    float chase = step(0.7, fract(segHash + t * uChaseSpeed * 0.1));
    
    float ringSdf = smoothstep(0.02, 0.0, d) * chase;
    vec3 ringCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.9, 0.9, 1.0), float(i) / 6.0);
    col += ringCol * ringSdf * uGlow;
  }
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
