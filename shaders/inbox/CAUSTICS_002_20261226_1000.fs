/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A swirling polar crystal-lens field bends intense optical caustics toward an asymmetric focal bloom, splitting reciprocal brightness ridges into vivid chromatic aberration arcs.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uWarp",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioKick = shapeAudio(uAudioLow) * 1.5;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  
  float dR = sin(r * uScale - t + ang * uWarp + uDispersion);
  float dG = sin(r * uScale - t + ang * uWarp);
  float dB = sin(r * uScale - t + ang * uWarp - uDispersion);
  
  float causticR = pow(1.0 / (abs(dR) + 0.05), uGlow);
  float causticG = pow(1.0 / (abs(dG) + 0.05), uGlow);
  float causticB = pow(1.0 / (abs(dB) + 0.05), uGlow);
  
  vec3 col = vec3(causticR, causticG, causticB) * 0.15;
  col *= (1.0 + audioKick);

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
