/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Swirling temperature fields pulse with high-contrast thermal gradients and razor-thin glowing isotherm contour lines.",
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
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float n = noise(p + vec2(t, -t));
  float T = clamp(n + uHeatBias + audioKick * 0.3, 0.0, 1.0);

  vec3 col = mix(vec3(0.0, 0.0, 0.5), vec3(1.0, 0.2, 0.0), smoothstep(0.0, 0.5, T));
  col = mix(col, vec3(1.0, 1.0, 0.8), smoothstep(0.5, 1.0, T));

  float contour = abs(sin(T * 30.0));
  col += vec3(1.0) * smoothstep(0.9, 1.0, contour) * uContourBoost;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
