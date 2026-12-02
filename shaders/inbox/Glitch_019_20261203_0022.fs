/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glitchAmount",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "waveFreq",
5      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 15.0
    },
    {
      "NAME": "splitDist",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = TIME * speed * 1.5;
  
  // Horizontal slice displacement
  float slice = floor(p.y * 20.0 + t * 2.0);
  float sliceOffset = (noise(vec2(slice, t)) - 0.5) * glitchAmount * 0.2;
  p.x += sliceOffset;
  
  // Wave distortion
  float wave = sin(p.y * waveFreq + t) * cos(p.x * 3.0 - t);
  
  // Cyber data-streams (vertical lines)
  float grid = abs(fract(p.x * 10.0 + wave * 0.5) - 0.5);
  float beam = smoothstep(0.48, 0.5, grid);
  float stream = step(0.7, fract(p.y * 5.0 - t * 2.0 + noise(vec2(floor(p.x * 10.0)))));
  
  float core = beam * stream * (1.0 - abs(p.y));
  
  // Chromatic aberration split
  vec2 uvR = uv + vec2(splitDist + wave * 0.01, 0.0);
  vec2 uvG = uv;
  vec2 uvB = uv - vec2(splitDist + wave * 0.01, 0.0);
  
  float rVal = smoothstep(0.2, 0.8, abs(sin(uvR.y * waveFreq + t + uvR.x * 5.0))) * core;
  float gVal = smoothstep(0.2, 0.8, abs(sin(uvG.y * waveFreq + t))) * core * 1.2;
  float bVal = smoothstep(0.2, 0.8, abs(sin(uvB.y * waveFreq + t - uvB.x * 5.0))) * core;
  
  vec3 col = vec3(rVal, gVal, bVal) * glowIntensity * 2.0;
  
  // Apply Hue Shift
  vec3 hsv = vec3(0.0);
  // Simple channel rotation for hue shift
  if (hueShift > 0.0) {
    float hs = hueShift * 6.28318;
    mat2 rot = mat2(cos(hs), -sin(hs), sin(hs), cos(hs));
    col.rg = rot * col.rg;
  }
  
  // Pure black background with strong contrast
  col = clamp(col, 0.0, 1.0);
  
  // Layer 3 alpha using max channel
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}