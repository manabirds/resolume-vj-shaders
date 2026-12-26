/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Full-frame faceted crystal structures refract light into prismatic diamond flashes across the entire display viewport.",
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
float facetPattern(vec2 p, float t) {
  vec2 q = fract(p * 1.5 + sin(t * 0.2)) - 0.5;
  return length(q);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float f1 = facetPattern(p + vec2(uDispersion, 0.0), t);
  float f2 = facetPattern(p, t);
  float f3 = facetPattern(p - vec2(uDispersion, 0.0), t);

  vec3 col = vec3(0.0);
  col.r = 1.0 - smoothstep(0.0, 0.5, f1);
  col.g = 1.0 - smoothstep(0.0, 0.5, f2);
  col.b = 1.0 - smoothstep(0.0, 0.5, f3);

  float glint = pow(1.0 - clamp(f2, 0.0, 1.0), 4.0) * (uSparkle + 4.0 * audioHigh);
  col += vec3(0.9, 0.95, 1.0) * glint;

  vec3 gem = vec3(0.05, 0.3, 0.7) * col.r + vec3(0.1, 0.8, 0.6) * col.g + vec3(0.7, 0.2, 0.9) * col.b;
  col = gem + col * 0.5;

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
