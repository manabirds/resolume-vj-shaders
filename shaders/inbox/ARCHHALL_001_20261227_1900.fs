/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] A symmetrical futuristic corridor of glowing rounded neon light arches recedes infinitely over a dark glossy wet mirror floor.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uArchSpacing",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uReflectBlur",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uFogDensity",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  // Wet mirror reflection split
  bool isReflected = uv.y < 0.0;
  vec2 cuv = uv;
  if (isReflected) {
    cuv.y = -cuv.y + sin(cuv.x * 20.0 + t * 4.0) * uReflectBlur * 0.05;
  }
  
  // Perspective corridor projection
  float z = 1.0 / (abs(cuv.y) + 0.05);
  float x = cuv.x * z;
  
  float archId = floor(z * uArchSpacing - t * 2.0);
  float archDist = fract(z * uArchSpacing - t * 2.0);
  
  float archShape = abs(abs(x) - 1.2) * smoothstep(0.0, 1.5, cuv.y);
  float neon = smoothstep(0.12, 0.02, archShape) * smoothstep(0.1, 0.4, archDist);
  neon *= (1.0 + bass * 2.0);
  
  vec3 col = vec3(0.02, 0.05, 0.1);
  vec3 archCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.9, 0.1, 0.8), fract(archId * 0.25));
  col += archCol * neon * uGlow;
  
  // Fog
  float fog = exp(-z * uFogDensity * 0.2);
  col *= fog;
  
  if (isReflected) {
    col *= 0.5;
    col.r *= 0.9;
  }
  
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
