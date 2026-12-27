/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "Uniform vertical fluted glass pillars slice and refract gliding pools of iridescent liquid light into crisp shimmering optical columns stretching cleanly from edge to edge.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRibs",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 4.0,
      "MAX": 64.0
    },
    {
      "NAME": "uRefraction",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  float mid = shapeAudio(uAudioMid);
  float ribCoord = fract(uv.x * uRibs);
  float normalOffset = sin(ribCoord * 6.2831853) * uRefraction;
  
  vec2 refUv = uv + vec2(normalOffset, 0.0);
  float fluid = sin(refUv.x * 3.0 + t) * cos(refUv.y * 3.0 - t);
  
  vec3 opalA = vec3(0.1, 0.8, 0.9);
  vec3 opalB = vec3(0.9, 0.3, 0.8);
  vec3 opalC = vec3(0.3, 0.9, 0.4);
  
  vec3 col = mix(opalA, opalB, sin(fluid * uIridescence + t) * 0.5 + 0.5);
  col += opalC * abs(normalOffset) * 2.0;
  col *= (1.0 + mid * 0.5);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
