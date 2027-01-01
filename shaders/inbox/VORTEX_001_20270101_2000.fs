/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A dense logarithmic spiral plasma vortex pulls high-frequency energy streams into a luminous central singularity.",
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
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float logSpace = log(max(r, 0.001)) * uSpiral - theta * uArms - t;
  
  float noise = sin(logSpace * 3.0 + sin(t) * 2.0) * cos(theta * 2.0 - t * 0.5);
  float plasma = pow(1.0 - abs(noise), 2.5) * uGlow;
  plasma *= (1.0 / (r * 0.8 + 0.2)) * (1.0 + audioMod * 1.5);
  
  vec3 col = vec3(plasma * 0.1, plasma * 0.6, plasma * 1.0);
  col += vec3(plasma * 0.8, plasma * 0.1, plasma * 0.9) * 0.5;
  col += vec3(plasma * 0.9, plasma * 0.7, plasma * 0.2) * 0.3;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
