/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings orbit a clean pitch-black center logo safe zone.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "uHarmonic",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 16.0
    },
    {
      "NAME": "uWaveAmp",
      "TYPE": "float",
      "DEFAULT": 0.08,
      "MIN": 0.0,
      "MAX": 0.25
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  float safeMask = step(uCenterGap, r);
  float audioLow = shapeAudio(uAudioLow);
  float audioMid = shapeAudio(uAudioMid);
  float audioHigh = shapeAudio(uAudioHigh);
  
  vec3 col = vec3(0.0);
  const int NUM_RINGS = 6;
  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i);
    float radiusBase = 0.45 + fi * 0.07;
    float bandAudio = mix(mix(audioLow, audioMid, fi / 6.0), audioHigh, fi / 6.0);
    
    float wave = uWaveAmp * (1.0 + bandAudio * 3.0) * sin(uHarmonic * theta + t * (1.0 + fi * 0.2));
    float dr = abs(r - (radiusBase + wave));
    float ring = smoothstep(0.012, 0.002, dr);
    
    vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.3, 0.2, 1.0), fi / 5.0);
    col += ringCol * ring * safeMask * uGlow;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
