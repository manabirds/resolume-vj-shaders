/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Thick volumetric neon light ribbons form massive festival gateway arches rushing forward into the deep void.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioLow",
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
  
  // Perspective tunnel coordinate
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float depth = fract(1.0 / (r + 0.1) - t * 0.5);
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float gateAngle = theta + fi * 1.5707963 + sin(t * 0.2) * 0.5;
    float arch = abs(sin(gateAngle * 3.0));
    
    float intensity = smoothstep(0.4, 0.0, abs(depth - (fi * 0.25 + bass * 0.1))) * arch;
    
    vec3 ribbonCol = mix(
      vec3(1.0, 0.0, 0.5),
      vec3(0.0, 0.9, 1.0),
      fi / 3.0
    );
    
    col += ribbonCol * intensity * uGlow * (1.0 + high);
  }
  
  col = col / (1.0 + col);
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
