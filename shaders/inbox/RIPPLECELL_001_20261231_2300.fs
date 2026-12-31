/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-source squared-amplitude standing-wave interference fields are quantized onto a razor-sharp anti-aliased diamond lattice matrix.",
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
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  vec2 gv = fract(p) - 0.5;
  
  float waveSum = 0.0;
  for(int i = 0; i < 3; i++) {
    float fi = float(i) * 2.094395;
    vec2 center = vec2(sin(t + fi), cos(t * 0.7 + fi)) * 2.0;
    float dist = length(uv * 3.0 - center);
    waveSum += sin(dist * 6.0 - t * 3.0);
  }
  
  float sqAmp = waveSum * waveSum * (0.5 + audioBass * uAudioGain);
  float lattice = max(abs(gv.x), abs(gv.y));
  float grid = smoothstep(0.05 + uCellCollapse * 0.1, 0.0, abs(lattice - 0.3));
  
  vec3 col = vec3(0.0, 0.6, 1.0) * sqAmp * grid * uGlow;
  col = acesApprox(col);
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
