/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A futuristic architectural corridor of rounded neon light arches recedes infinitely into a deep vanishing point over a dark glossy wet mirror floor.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uArchSpacing",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "uReflectBlur",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uFogDensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  float zVal = uArchSpacing * 4.0;
  
  // Perspective mapping for corridor
  float horizon = -0.1;
  if (uv.y < horizon) {
    // Wet mirror floor reflection
    float invY = 1.0 / max(horizon - uv.y + uReflectBlur * 0.1 * sin(uv.x * 20.0 + TIME * 3.0), 0.001);
    vec2 fuv = vec2(uv.x * invY, invY);
    float z = mod(fuv.y - TIME * uSpeed * 2.0, zVal);
    float archDist = abs(abs(fuv.x) - (1.5 + audioL * 0.5));
    float neon = smoothstep(0.15, 0.02, archDist) * exp(-z * 0.3);
    col += vec3(0.0, 0.8, 1.0) * neon * uGlow * 0.6;
    col += vec3(0.6, 0.0, 0.8) * smoothstep(0.8, 0.0, abs(fuv.x)) * 0.1;
  } else {
    // Upper architectural arches
    float invY = 1.0 / max(uv.y - horizon, 0.001);
    vec2 auv = vec2(uv.x * invY, invY);
    float z = mod(auv.y - TIME * uSpeed * 2.0, zVal);
    float arch = abs(length(auv) - (2.0 + audioM));
    float neon = smoothstep(0.12, 0.01, arch) * exp(-z * 0.25);
    col += vec3(0.0, 0.9, 1.0) * neon * uGlow;
    col += vec3(0.9, 0.1, 0.7) * smoothstep(0.05, 0.0, abs(auv.x - 1.2)) * exp(-z * 0.2);
  }
  
  // Atmospheric haze
  float fog = exp(-abs(uv.y - horizon) * uFogDensity * 3.0);
  col += vec3(0.05, 0.02, 0.1) * fog;
  
  // Tonemapping
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
