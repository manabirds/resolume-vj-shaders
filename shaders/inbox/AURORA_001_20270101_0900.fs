/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Full-frame curtains of striated geomagnetic vapor bend steeply above a dark horizon arc, pierced by shimmering vertical field streamers driven by rapid anisotropic FBM solar-wind shear.",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
  return sin(p.x * 4.0 + sin(p.y * 3.0)) * cos(p.y * 4.0 - cos(p.x * 3.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float audioBoost = shapeAudio(uAudioMid) * 0.4;
  
  vec2 st = vec2(uv.x * uScale, uv.y * 0.3 + uHeight);
  float n = noise(st + vec2(t * 0.5, -t * 0.2));
  n += 0.5 * noise(st * 2.0 - vec2(t * 0.8, t * 0.3));
  
  float curtain = smoothstep(-0.2, 0.8, n - uv.y);
  float verticalFade = smoothstep(-0.5, 0.5, uv.y + 0.2);
  
  vec3 col = mix(vec3(0.0, 0.6, 0.4), vec3(0.4, 0.1, 0.8), uv.y + 0.5);
  col *= curtain * verticalFade * (uIntensity + audioBoost);
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
