/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric stage blinder strobe bars flash intense DMX-style light bursts along the outer architectural borders.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 16.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uBarAngle",
      "TYPE": "float",
      "DEFAULT": 0.785,
      "MIN": 0.0,
      "MAX": 1.57
    },
    {
      "NAME": "uDotDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uStrobeDuty",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.1,
      "MAX": 0.45
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec2 suv = vec2(abs(uv.x), abs(uv.y));
  
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float offset = (fi - 3.5) * 0.12;
    
    float c = cos(uBarAngle);
    float s = sin(uBarAngle);
    vec2 p = vec2(c * suv.x - s * suv.y, s * suv.x + c * suv.y);
    
    float distToBar = abs(p.y - offset);
    float barMask = smoothstep(0.04, 0.005, distToBar);
    
    float cellId = floor((p.x + t * 0.5) * uDotDensity);
    float cellHash = fract(sin(cellId * 12.9898 + fi * 78.233) * 43758.5453);
    
    float strobe = step(1.0 - uStrobeDuty - bass * 0.3, fract(t * 2.0 + cellHash));
    float dotMask = smoothstep(0.4, 0.1, abs(fract((p.x + t * 0.5) * uDotDensity) - 0.5));
    
    float intensity = barMask * dotMask * (strobe + high * 0.5) * uGlnw;
    
    vec3 barCol = mix(
      vec3(0.0, 0.8, 1.0),
      vec3(1.0, 1.0, 1.0),
      cellHash
    );
    
    col += barCol * intensity;
  }
  
  col = col / (1.0 + col);
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
