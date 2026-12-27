/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A multi-source squared-amplitude standing-wave interference field is quantized onto an anti-aliased diamond-square lattice.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCellCollapse",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float bass = shapedFft(audioBass, TIME, 0.5) * uAudioGain;
  float med = shapedFft(audioMed, TIME, 0.7) * uAudioGain;
  
  vec2 p = uv * uScale;
  // Isometric diamond transform
  vec2 ip = vec2(p.x + p.y, p.y - p.x);
  vec2 cell = floor(ip);
  vec2 f = fract(ip) - 0.5;
  
  // Multi-source interference
  float wave = 0.0;
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    vec2 center = vec2(sin(t + fi * 1.25), cos(t * 0.8 + fi * 0.9)) * 3.0;
    float dist = length(p - center);
    wave += sin(dist * 2.0 - t * 3.0 + fi);
  }
  float amp = wave * wave * 0.2;
  
  float gridDist = max(abs(f.x), abs(f.y));
  float aa = fwidth(gridDist);
  float lattice = 1.0 - smoothstep(0.4 - uCellCollapse * 0.2, 0.45, gridDist);
  
  vec3 col = vec3(0.0, 0.7, 1.0) * amp * lattice * uGlow * (1.0 + bass);
  col += vec3(0.9, 0.2, 0.8) * (1.0 - lattice) * amp * med;
  
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum);
  alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
