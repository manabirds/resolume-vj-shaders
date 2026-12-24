/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves with chromatic dispersion on pure black.",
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
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
    mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x),
    f.y
  );
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 4; i++) {
    if (float(i) >= uWaves) continue;
    float wavePhase = fract(t * 0.5 - float(i) * 0.25);
    float radius = wavePhase * 0.8 + audioBoost * 0.15;
    float angDist = noise(vec2(a * 3.0, float(i) * 4.0 + t)) * uJaggedness;
    float dist = abs(r - radius + angDist);
    float intensity = smoothstep(0.04, 0.0, dist) * (1.0 - wavePhase);
    
    float disp = uDispersion;
    float rChan = smoothstep(0.04, 0.0, abs(r - radius + angDist - disp)) * (1.0 - wavePhase);
    float bChan = smoothstep(0.04, 0.0, abs(r - radius + angDist + disp)) * (1.0 - wavePhase);
    
    col += vec3(rChan, intensity, bChan) * 1.5;
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
