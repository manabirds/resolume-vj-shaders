/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A dynamic thermography heat-map and isotherm contours fill the entire frame with vibrant temperature gradients.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.4,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uContourBoost",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHeatBias",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -0.4,
      "MAX": 0.4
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float n = sin(uv.x + t) * cos(uv.y - t) + sin(length(uv) * 2.0 - t * 2.0);
  float temp = clamp(0.5 + 0.5 * n + uHeatBias + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.2, 0.0, 1.0);
  
  vec3 col = mix(vec3(0.0, 0.0, 0.5), vec3(1.0, 0.0, 0.8), temp);
  col = mix(col, vec3(1.0, 1.0, 0.0), smoothstep(0.7, 1.0, temp));
  
  float contour = abs(sin(temp * 20.0));
  col += vec3(1.0) * smoothstep(0.05, 0.0, contour) * uContourBoost;
  
  gl_FragColor = vec4(col, 1.0);
}
