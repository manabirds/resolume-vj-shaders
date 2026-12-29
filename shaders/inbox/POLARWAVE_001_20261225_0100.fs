/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings orbiting clean center safe zone.",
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
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.6
    },
    {
      "NAME": "uHarmonic",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 3.0,
      "MAX": 16.0
    },
    {
      "NAME": "uWaveAmp",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.02,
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float r0 = uCenterGap + fi * 0.08;
    float audioBand = (i < 2) ? audioL : ((i < 4) ? audioM : audioH);
    float wave = r0 + (uWaveAmp + audioBand * 0.1) * sin(uHarmonic * theta + t * (1.0 + fi * 0.2));
    
    float dist = abs(r - wave);
    float ring = smoothstep(0.015, 0.0, dist) * uGlow;

    vec3 ringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / 5.0);
    col += ringCol * ring * (1.0 + audioBand * 2.0);
  }

  // Center logo safe zone mask
  col *= smoothstep(uCenterGap - 0.05, uCenterGap, r);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
