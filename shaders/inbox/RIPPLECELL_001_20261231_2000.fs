/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-source standing waves create squared-amplitude interference patterns quantized precisely onto an anti-aliased diamond lattice matrix.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float audioBoost = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);
  
  mat2 rot = mat2(0.707, -0.707, 0.707, 0.707);
  vec2 p = rot * uv * uScale;
  
  float wave1 = sin(length(p - vec2(2.0, 2.0)) - t * 3.0);
  float wave2 = sin(length(p + vec2(2.0, -2.0)) - t * 3.0);
  float wave3 = cos(length(p - vec2(-2.0, 2.0)) - t * 2.5);
  
  float totalWave = (wave1 + wave2 + wave3) / 3.0;
  float sqAmp = totalWave * totalWave * (1.0 + audioBoost * 1.5);
  
  vec2 grid = fract(p) - 0.5;
  float lattice = max(abs(grid.x), abs(grid.y));
  float gridLine = smoothstep(0.45, 0.48, lattice);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.7, 1.0) * sqAmp * uGlow;
  col += vec3(0.8, 0.2, 1.0) * gridLine * sqAmp * 0.8;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
