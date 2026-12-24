/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Logarithmic spiral plasma vortex spatial main visual loop.",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "uSpeed",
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
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float kick = shapeAudio(uAudioLow);
    
    float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms - t;
    float plasma = pow(1.0 - abs(sin(spiralCoord)), 2.5) * uGlow;
    
    vec3 col = primaryColor.rgb * plasma * (1.0 + kick * 0.5);
    col += vec3(0.2, 0.0, 0.5) * (1.0 / (r + 0.2));
    col = col / (col + vec3(1.0));
    
    gl_FragColor = vec4(col, 1.0);
}
