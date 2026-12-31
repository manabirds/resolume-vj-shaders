/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical rows of quantized LED spectrum bricks erupt outward from a clean horizontal axis over pitch blackness, leaving bright detached peak-hold caps drifting gently back down.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 8.0,
      "MAX": 32.0
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
      "MAX": 40.0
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);
  
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float barId = floor(p.x * uBarCount);
  float barHeight = 0.3 + 0.3 * sin(barId * 0.5 + t) + (barId < uBarCount * 0.3 ? bass : (barId < uBarCount * 0.7 ? mid : high)) * 0.5;
  
  if (p.x < 0.8) {
    float segY = floor(abs(p.y) * uSegments);
    float activeSegs = barHeight * uSegments;
    
    if (segY < activeSegs) {
      vec3 brickCol = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.2, 0.8), segY / uSegments);
      col = brickCol * (segY == floor(activeSegs - 1.0) ? 2.0 : 1.0);
    }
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
