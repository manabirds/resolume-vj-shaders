/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A 5-fold aperiodic Penrose quasicrystal lattice carved from obsidian glass glows with golden-ratio cyan and gold ridges.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 6.5,
      "MIN": 3.0,
      "MAX": 14.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGoldMix",
      "TYPE": "float",
      "DEFAULT": 0.55,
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
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  float s = 0.0;
  float ridgeMin = 10.0;
  for (int i = 0; i < 5; i++) {
    float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
    float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6);
    s += w;
    ridgeMin = min(ridgeMin, abs(w));
  }

  float pattern = smoothstep(0.05, 0.0, ridgeMin);
  vec3 col = vec3(0.05, 0.07, 0.12);
  vec3 cyanCol = vec3(0.02, 0.7, 0.83);
  vec3 goldCol = vec3(0.96, 0.77, 0.41);

  col += mix(cyanCol, goldCol, uGoldMix) * pattern * uGlow * 2.5;
  col += cyanCol * max(0.0, s * 0.1);

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
