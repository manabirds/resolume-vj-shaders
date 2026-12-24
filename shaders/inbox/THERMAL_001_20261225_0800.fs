/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours with Inferno palette.",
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
float noise(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
  float f = 0.0;
  float w = 0.5;
  for (int i = 0; i < 4; i++) {
    f += w * noise(p);
    p = p * 2.0;
    w *= 0.5;
  }
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t)) * 0.2;
  
  vec2 p = uv * uScale + tCircle;
  float q = fbm(p + vec2(t * 0.5, -t * 0.3));
  float T = clamp(fbm(p + q + vec2(-t * 0.2, t * 0.4)) + uHeatBias, 0.0, 1.0);
  
  float audioPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  T = clamp(T + audioPulse * 0.3, 0.0, 1.0);
  
  // Inferno / Ironbow color ramp approximation
  vec3 col = vec3(0.0);
  col = mix(col, vec3(0.0, 0.0, 0.5), smoothstep(0.0, 0.2, T));
  col = mix(col, vec3(0.5, 0.0, 0.5), smoothstep(0.2, 0.4, T));
  col = mix(col, vec3(0.9, 0.1, 0.3), smoothstep(0.4, 0.7, T));
  col = mix(col, vec3(1.0, 0.6, 0.1), smoothstep(0.7, 0.9, T));
  col = mix(col, vec3(1.0, 1.0, 0.8), smoothstep(0.9, 1.0, T));
  
  float contour = abs(sin(T * 30.0));
  contour = pow(contour, 4.0) * uContourBoost;
  col += vec3(contour);
  
  gl_FragColor = vec4(col, 1.0);
}
