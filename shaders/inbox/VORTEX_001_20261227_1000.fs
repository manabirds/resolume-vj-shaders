/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "Blazing plasma arms coil tightly along a warped log-polar funnel spanning the full frame, accelerating violently inward around an off-center vortex eye laced with radiant shear arcs.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uArms",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uSpiral",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.8
    },
    {
      "NAME": "uAudioLow",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float kick = shapeAudio(uAudioLow);
  float logR = log(max(r, 0.001));
  float spiralCoord = logR * uSpiral - theta * uArms - t;
  
  float plasma = pow(1.0 - abs(sin(spiralCoord)), 2.5);
  plasma *= smoothstep(1.5, 0.0, r);
  
  vec3 sapphire = vec3(0.05, 0.2, 0.9);
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 gold = vec3(1.0, 0.8, 0.2);
  
  vec3 col = mix(sapphire, cyan, plasma) * uGlow * (1.0 + kick * 2.0);
  col += gold * pow(plasma, 4.0);
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
