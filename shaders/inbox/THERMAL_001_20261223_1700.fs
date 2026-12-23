/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours with Inferno palette.",
  "TYPE": "SOURCE",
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
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.5, 0.1, 1.0]
    }
  ]
}*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 infernoRamp(float t) {
    vec3 c0 = vec3(0.000, 0.000, 0.165);
    vec3 c1 = vec3(0.400, 0.050, 0.560);
    vec3 c2 = vec3(0.850, 0.250, 0.350);
    vec3 c3 = vec3(0.990, 0.700, 0.100);
    vec3 c4 = vec3(1.000, 1.000, 0.800);
    
    if (t < 0.25) return mix(c0, c1, t * 4.0);
    if (t < 0.50) return mix(c1, c2, (t - 0.25) * 4.0);
    if (t < 0.75) return mix(c2, c3, (t - 0.50) * 4.0);
    return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * uScale;
    float kick = shapeAudio(uAudioLow);
    
    float n = sin(p.x + t) * cos(p.y - t) + sin(length(p) * 2.0 - t * 1.5);
    float temp = clamp(0.5 + 0.5 * n + uHeatBias + kick * 0.3, 0.0, 1.0);
    
    float contour = abs(sin(temp * 20.0));
    contour = pow(contour, 2.0) * uContourBoost;
    
    vec3 col = infernoRamp(temp);
    col += vec3(contour) * primaryColor.rgb;
    col = col / (col + vec3(1.0));
    
    gl_FragColor = vec4(col, 1.0);
}
