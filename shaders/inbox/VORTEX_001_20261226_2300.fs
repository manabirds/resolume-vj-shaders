/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A logarithmic spiral plasma vortex fills the full frame with hypnotic converging energy bands and high-speed motion.",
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
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float logSpiral = log(max(r, 0.001)) * uSpiral - theta * uArms + t;
  float vortex = sin(logSpiral) * 0.5 + 0.5;
  vortex = pow(vortex, 2.5);

  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.05, 0.7, 0.9);
  vec3 sapphire = vec3(0.1, 0.2, 0.8);
  vec3 gold = vec3(0.9, 0.7, 0.2);

  col += mix(sapphire, cyan, vortex) * uGlow * (1.0 + 1.5 * kick);
  col += gold * pow(vortex, 4.0) * uGlow;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
