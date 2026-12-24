/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer on pure black.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 6.28318);
  float x = abs(uv.x) * uBarCount;
  float colId = floor(x);
  
  float audioEnv = mix(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), colId / uBarCount);
  float height = (sin(colId * 0.5 + t) * 0.5 + 0.5) * 0.6 + audioEnv * 0.8;
  
  float seg = fract(uv.y * uSegments + 0.5);
  float bar = step(0.2, seg) * step(abs(uv.y), height * 0.4);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * bar;
  if (abs(uv.y) > height * 0.35 && abs(uv.y) < height * 0.4) {
    col = vec3(1.0, 0.0, 0.8);
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
