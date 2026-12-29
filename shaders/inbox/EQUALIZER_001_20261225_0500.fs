/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with multi-band audio reactivity.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  float pX = abs(uv.x);
  float bass = shapeAudio(uAudioLow);
  float mid = shapeAudio(uAudioMid);
  float high = shapeAudio(uAudioHigh);

  vec3 col = vec3(0.0);

  if (pX < 0.8 && uv.y > -0.5 && uv.y < 0.5) {
    float barId = floor(pX * uBarCount);
    float barHeight = 0.2 + 0.3 * sin(barId * 0.5 + t) + (barId < 4.0 ? bass : (barId < 10.0 ? mid : high)) * 0.5;

    float segId = floor((uv.y + 0.5) * uSegments);
    float activeSeg = step(segId / uSegments, barHeight);

    float tick = smoothstep(0.05, 0.0, abs(fract((uv.y + 0.5) * uSegments) - 0.5));
    
    vec3 barCol = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.2, 0.8), barId / uBarCount);
    col += barCol * activeSeg * (0.8 + tick * 0.4);
  }

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma) * smoothstep(1.1, 0.7, pX);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
