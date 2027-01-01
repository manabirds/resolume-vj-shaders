/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Vibrant thermal heat gradients shift across topographic isotherm bands simulating high-energy infrared imagery.",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    float n = sin(p.x + t) * cos(p.y - t) + sin(length(p) - t * 2.0);
    n += shapeAudio(uAudioLow) * 0.5;
    float thermal = clamp(n * 0.5 + 0.5 + uHeatBias, 0.0, 1.0);
    float contour = abs(fract(thermal * 12.0) - 0.5) * 2.0;
    contour = pow(contour, 4.0) * uContourBoost;
    vec3 col = mix(vec3(0.0, 0.0, 0.5), vec3(0.5, 0.0, 0.8), thermal);
    col = mix(col, vec3(1.0, 0.2, 0.0), smoothstep(0.4, 0.7, thermal));
    col = mix(col, vec3(1.0, 1.0, 0.0), smoothstep(0.7, 1.0, thermal));
    col += vec3(contour);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
