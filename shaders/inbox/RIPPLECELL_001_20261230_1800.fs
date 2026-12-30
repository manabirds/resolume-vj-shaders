/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-source standing waves interfere across an anti-aliased diamond-square lattice, producing quantized energy nodes.",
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
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float bass = shapedFft(audioBass, TIME, 1.0);
  float med = shapedFft(audioMed, TIME, 1.5);
  float high = shapedFft(audioHigh, TIME, 2.0);
  
  vec2 p = uv * (uScale + bass * 4.0 * uAudioGain);
  vec2 q = vec2(p.x + p.y, p.x - p.y) * 0.7071;
  
  float waveSum = 0.0;
  for (int i = 0; i < 5; i++) {
    float fi = float(i) * 1.2566;
    vec2 center = vec2(sin(t + fi), cos(t * 0.7 - fi)) * 1.5;
    float dist = length(uv - center);
    waveSum += sin(dist * 12.0 - t * 3.0 + fi) / (dist + 0.2);
  }
  
  float sqAmp = waveSum * waveSum * 0.15;
  
  vec2 fq = fract(q) - 0.5;
  vec2 fw = fwidth(q);
  float grid = max(smoothstep(0.48, 0.5 - fw.x * 2.0, abs(fq.x)), smoothstep(0.48, 0.5 - fw.y * 2.0, abs(fq.y)));
  
  float collapseFactor = uCellCollapse * (1.0 + 0.3 * med);
  float nodeMask = mix(1.0, step(0.3, abs(fq.x) * abs(fq.y)), collapseFactor);
  
  float intensity = sqAmp * grid * nodeMask * uGlow;
  
  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 magenta = vec3(1.0, 0.1, 0.8);
  vec3 white = vec3(1.0);
  
  col += cyan * intensity * (1.0 + high * 0.5);
  col += magenta * intensity * abs(fq.x) * 2.0;
  col += white * pow(intensity, 2.0);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, luma);
  alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
