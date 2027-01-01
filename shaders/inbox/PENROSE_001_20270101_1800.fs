/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Aperiodic Penrose quasicrystal lattices carved from dark glass glow with golden-ratio cyan and champagne ridges. [Layer4 / Main Visual]",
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
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    float s = 0.0;
    float ridgeMin = 10.0;
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.25663706;
        float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t);
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }
    float pattern = smoothstep(0.0, 0.15, ridgeMin);
    vec3 obsidian = vec3(0.02, 0.03, 0.07);
    vec3 cyan = vec3(0.02, 0.71, 0.83);
    vec3 gold = vec3(0.96, 0.76, 0.41);
    vec3 col = mix(obsidian, cyan, (1.0 - pattern) * uGlow);
    col = mix(col, gold, (1.0 - pattern) * uGoldMix);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
