/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Full-frame swirling plasma arms coil exponentially down an off-axis abyssal funnel in log-polar space, shearing into feathered luminous filaments under relentless differential inward suction.",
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float logR = log(max(r, 0.001)) * uSpiral - theta * uArms;
  float plasma = sin(logR + t * 2.0 + audioKick);
  plasma = pow(1.0 - abs(plasma), 2.5);

  vec3 col = mix(vec3(0.02, 0.05, 0.15), vec3(0.0, 0.8, 1.0), plasma * uGlow);
  col += vec3(0.8, 0.2, 0.9) * (1.0 - smoothstep(0.0, 0.5, r));

  gl_FragColor = vec4(col, 1.0);
}
