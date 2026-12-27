/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "Tall vertically striated ionization curtains sweep across wide panoramic S-curves filling the full frame, rippling vivid luminous rays skyward as geomagnetic winds push folded crests sideways.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uHeight",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.1,
      "MAX": 0.7
    },
    {
      "NAME": "uIntensity",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
  return sin(p.x) * cos(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  float mid = shapeAudio(uAudioMid);
  vec2 st = vec2(uv.x * uScale, uv.y * 0.2 + sin(uv.x * 2.0 + t) * 0.3);
  
  float n = 0.0;
  float amp = 1.0;
  for(int i = 0; i < 3; i++) {
    n += noise(st * amp + vec2(0.0, t)) / amp;
    amp *= 2.0;
  }
  
  float curtain = smoothstep(-0.2, uHeight, uv.y + n * 0.25);
  curtain *= smoothstep(0.6, 0.1, abs(uv.y));
  
  vec3 emerald = vec3(0.0, 0.9, 0.5);
  vec3 cyan = vec3(0.1, 0.8, 1.0);
  vec3 violet = vec3(0.5, 0.2, 0.9);
  
  vec3 col = mix(emerald, cyan, sin(st.x + t) * 0.5 + 0.5);
  col = mix(col, violet, abs(uv.y));
  
  col *= curtain * uIntensity * (1.0 + mid * 1.5);
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
