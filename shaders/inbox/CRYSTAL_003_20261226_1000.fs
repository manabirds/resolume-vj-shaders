/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Looking straight up into a rotating crystal chandelier core, iterated polyhedral mirror folds fracture beams into symmetrical spectral shards and crisp diamond starbursts.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioHigh",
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
  float audioHighBoost = shapeAudio(uAudioHigh) * 1.5;

  float r = length(uv);
  float ang = atan(uv.y, uv.x) + t * 0.5;
  
  for (int i = 0; i < 3; i++) {
    ang = abs(mod(ang, 1.04719755) - 0.523598775);
    r = abs(r - 0.2) * uScale;
  }
  
  float facet = sin(r * 15.0 + ang * 8.0 + t * 2.0);
  float glint = pow(clamp(facet, 0.0, 1.0), 4.0) * uSparkle * (1.0 + audioHighBoost);
  
  vec3 sapphire = vec3(0.05, 0.2, 0.8);
  vec3 cyan = vec3(0.1, 0.9, 1.0);
  vec3 magenta = vec3(1.0, 0.1, 0.7);
  vec3 pearl = vec3(1.0);
  
  vec3 col = mix(sapphire, cyan, sin(ang * 3.0 + t) * 0.5 + 0.5);
  col += mix(magenta, pearl, glint);
  col *= (1.5 - r * 0.3);

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
