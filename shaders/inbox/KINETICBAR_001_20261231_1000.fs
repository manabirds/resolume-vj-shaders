/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Articulated pairs of luminous kinetic stage bars tilt and scissor in choreographed symmetry across an empty black arena while trailing crisp chase pulses along sleek bar housings.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 12.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.3,
      "MAX": 1.4
    },
    {
      "NAME": "uStrobe",
      "TYPE": "float",
      "DEFAULT": 0.5,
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    if (fi >= uBarCount) continue;
    
    float yPos = (fi - uBarCount * 0.5 + 0.5) * (uSpread / max(uBarCount, 1.0));
    float angle = sin(t + fi * 0.5) * 0.4;
    
    mat2 rotM = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 barP = rotM * (p - vec2(0.2, yPos));
    
    float capsule = length(vec2(barP.x, max(0.0, abs(barP.y) - 0.25))) - 0.015;
    float chase = step(0.8, fract(t * 1.5 + fi * 0.15));
    
    vec3 barCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.6, 0.1), fi / max(uBarCount, 1.0));
    col += barCol * (0.004 / max(abs(capsule), 0.001)) * (1.0 + chase * uStrobe * 2.5 + audioHigh * 2.0);
    col += vec3(1.0) * (0.001 / max(abs(capsule), 0.001)) * step(capsule, 0.0);
  }
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
