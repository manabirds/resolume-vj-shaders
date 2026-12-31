/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric energy blast waves expand outward with sharp chromatic aberration spikes, leaving a vast pitch-black sanctuary at the viewport center.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uWaves",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.0,
      "MAX": 0.08
    },
    {
      "NAME": "uJaggedness",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.0,
      "MAX": 0.18
    },
    {
      "NAME": "uAudioLow",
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
float noise(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float audioBoost = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 4; i++) {
    if (float(i) >= uWaves) continue;
    float fi = float(i);
    float phase = fract(t * 0.25 - fi * 0.25 + audioBoost * 0.2);
    float radius = phase * 0.9;
    
    float jagged = sin(theta * 16.0 + t * 2.0) * uJaggedness;
    float distR = r - (radius + jagged);
    
    float rChan = smoothstep(0.03, 0.0, abs(distR - uDispersion));
    float gChan = smoothstep(0.03, 0.0, abs(distR));
    float bChan = smoothstep(0.03, 0.0, abs(distR + uDispersion));
    
    vec3 waveCol = vec3(rChan, gChan * 1.2, bChan * 1.5);
    float attenuation = (1.0 - phase) * (1.0 + audioBoost);
    col += waveCol * attenuation;
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
