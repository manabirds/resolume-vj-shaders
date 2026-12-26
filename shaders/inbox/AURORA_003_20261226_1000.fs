/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Viewed from low planetary orbit, curl-warped aurora ribbons crown the curved atmospheric terminator limb as high-altitude magnetic flux streams ripple along the horizon arc.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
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
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioBoost = shapeAudio(uAudioMid) * 1.5;

  vec2 p = vec2(uv.x * uScale, uv.y * 0.2);
  float wave = sin(p.x + t) * cos(p.y * 2.0 - t * 0.5);
  float curtain = smoothstep(uHeight - 0.2, uHeight, uv.y + wave * 0.1) * smoothstep(uHeight + 0.5, uHeight, uv.y);
  
  vec3 emerald = vec3(0.05, 1.0, 0.4);
  vec3 cyan = vec3(0.0, 0.8, 1.0);
  vec3 violet = vec3(0.5, 0.1, 0.9);
  
  vec3 col = mix(emerald, cyan, curtain);
  col += violet * pow(curtain, 2.0) * uIntensity * (1.0 + audioBoost);

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
