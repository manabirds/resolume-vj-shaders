/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A dynamic thermography heat-map fills the frame with boiling inferno temperature fields and crisp screen-space derivative isotherm contours.",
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
vec3 infernoPalette(float t) {
  vec3 a = vec3(0.15, 0.05, 0.35);
  vec3 b = vec3(0.85, 0.35, 0.15);
  vec3 c = vec3(0.95, 0.85, 0.25);
  vec3 d = vec3(0.1, 0.2, 0.4);
  if (t < 0.5) {
    return mix(a, b, t * 2.0);
  } else {
    return mix(b, c, (t - 0.5) * 2.0);
  }
}

float noise2D(vec2 p) {
  return sin(p.x * 4.0) * cos(p.y * 4.0) * 0.5 + 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  p += vec2(sin(t * 0.5), cos(t * 0.3)) * 0.5;
  
  float field = 0.0;
  field += sin(p.x + t) * cos(p.y - t);
  field += sin(p.x * 2.0 - t * 1.5) * 0.5;
  field += noise2D(p + t * 0.2) * 0.4;
  
  float T = clamp((field * 0.5 + 0.5) + uHeatBias + audioKick * 0.3, 0.0, 1.0);
  
  vec3 col = infernoPalette(T);
  
  float contour = abs(fract(T * 12.0) - 0.5) / fwidth(T * 12.0);
  float contourLine = clamp(1.0 - contour, 0.0, 1.0);
  col += vec3(1.0, 0.9, 0.7) * contourLine * uContourBoost;
  
  col = (1.0 - exp(-col * 1.3));
  
  gl_FragColor = vec4(col, 1.0);
}
