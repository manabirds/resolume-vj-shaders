/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] A 5-fold aperiodic Penrose quasicrystal lattice carved from obsidian glass shimmers with glowing golden-ratio ridges.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = TIME * uSpeed * 0.4;
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  
  // Sum 5-fold cosine waves for quasicrystal lattice
  float s = 0.0;
  float ridgeMin = 10.0;
  for (int i = 0; i < 5; i++) {
    float ang = float(i) * 1.25663706 + 0.05 * sin(t);
    float w = cos(dot(uv, vec2(cos(ang), sin(ang))) * 1.5 + t * 0.5);
    s += w;
    ridgeMin = min(ridgeMin, abs(w));
  }
  
  float ridge = smoothstep(0.15, 0.01, ridgeMin);
  vec3 col = vec3(0.05, 0.07, 0.12);
  vec3 goldColor = mix(vec3(0.0, 0.85, 1.0), vec3(0.96, 0.77, 0.41), uGoldMix);
  
  col += goldColor * ridge * uGlow * (1.5 + bass * 2.0);
  col += vec3(0.3, 0.2, 0.8) * (s * 0.1 + 0.5);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
