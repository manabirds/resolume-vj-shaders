/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric neon audio spectrum bars bounce upward from the lower frame edge with crisp peak-hold decay markers and vibrant color gradients.",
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  float symX = abs(uv.x);
  float edgeFade = smoothstep(1.15, 0.75, symX);
  
  vec3 col = vec3(0.0);
  if (uv.y > -0.5 && uv.y < 0.5) {
    float barId = floor(symX * uBarCount);
    float barUvX = fract(symX * uBarCount);
    
    float audioEnv = mix(
      shapeAudio(uAudioLow),
      mix(shapeAudio(uAudioMid), shapeAudio(uAudioHigh), barId / uBarCount),
      barId / uBarCount
    );
    
    float wave = sin(barId * 0.5 + t * 2.0) * 0.2 + 0.3;
    float height = clamp(wave + audioEnv * 0.8, 0.1, 0.9);
    
    float segY = floor((uv.y + 0.5) * uSegments);
    float segUvY = fract((uv.y + 0.5) * uSegments);
    
    float threshold = height * uSegments;
    if (segY < threshold && barUvX > 0.15 && barUvX < 0.85 && segUvY > 0.15) {
      float ratio = segY / uSegments;
      vec3 cLow = vec3(0.0, 0.6, 1.0);
      vec3 cMid = vec3(0.0, 1.0, 0.8);
      vec3 cTop = vec3(1.0, 0.1, 0.7);
      
      col = mix(cLow, cMid, ratio);
      if (ratio > 0.8) col = cTop;
      col *= (1.2 + audioEnv);
    }
  }
  
  col *= edgeFade;
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
