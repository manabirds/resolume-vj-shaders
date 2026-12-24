/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with peak hold.",
  "CREDIT": "VJ Artist",
  "CATEGORIES": ["EQUALIZER"],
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
  float tLoop = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float x = abs(uv.x) * uBarCount;
  float colId = floor(x);
  float fX = fract(x);
  
  float freqFactor = 1.0 - (colId / uBarCount);
  float audioVal = mix(mix(audioLow, audioMid, freqFactor), audioHigh, freqFactor * freqFactor);
  
  float barHeight = (0.3 + 0.4 * sin(colId + tLoop) + 0.5 * audioVal);
  float y = (uv.y + 0.5) * uSegments;
  float segId = floor(y);
  
  float active = step(segId, barHeight * uSegments) * step(0.1, fX) * step(fX, 0.9);
  float peak = step(abs(segId - barHeight * uSegments), 1.0);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.8, 1.0) * active;
  col += vec3(1.0, 0.0, 0.8) * peak;
  
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
