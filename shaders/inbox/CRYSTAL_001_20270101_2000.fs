/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Sharp faceted crystal cells split incoming light into prismatic diamond sparkles across the entire display.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = uv * uScale;
  vec2 f = fract(p) - 0.5;
  
  float audioMod = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float facet = abs(f.x) + abs(f.y) + sin(t + dot(floor(p), vec2(1.0, 2.0))) * 0.2;
  float sparkle = pow(max(1.0 - facet * 2.0, 0.0), 4.0) * uSparkle * (1.0 + audioMod * 2.0);
  
  vec3 col = vec3(
    sparkle * (1.0 + uDispersion),
    sparkle,
    sparkle * (1.0 - uDispersion)
  );
  
  col += vec3(0.1, 0.5, 0.9) * sparkle;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
