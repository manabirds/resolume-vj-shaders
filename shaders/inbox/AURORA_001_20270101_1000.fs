/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Translucent folded aurora veils radiate overhead from a sweeping magnetic crown in zenithal projection, layering directional FBM ionization sheets that ripple continuously through deep polar night.",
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
float noise(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}
float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for(int i = 0; i < 3; i++) {
    v += a * noise(p);
    p = p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

  vec2 st = vec2(uv.x * uScale, uv.y * 0.2 + t);
  float n = fbm(st);
  
  float curtain = smoothstep(uHeight, uHeight + 0.4, uv.y + n * 0.3);
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = mix(vec3(0.02, 0.1, 0.15), vec3(0.0, 0.8, 0.5), curtain);
  col += vec3(0.1, 0.3, 0.7) * (1.0 - abs(uv.x)) * curtain;
  col *= uIntensity * (1.0 + audioBoost * 1.5);

  gl_FragColor = vec4(col, 1.0);
}
