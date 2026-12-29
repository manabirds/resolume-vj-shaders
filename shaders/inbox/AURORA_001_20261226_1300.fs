/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Cascading sheets of iridescent green and violet light ripple downward in layered vertical folds across the full frame.",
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
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float mix1 = mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x);
  float mix2 = mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x);
  return mix(mix1, mix2, f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  vec2 shift = vec2(100.0);
  mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = rot * p * 2.0 + shift;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    float yOffset = uv.y + sin(t * 0.5 + fi) * 0.1;
    vec2 st = vec2(uv.x * uScale + fi * 1.5, yOffset * 0.2 - t * (0.2 + fi * 0.05));
    float n = fbm(st);
    
    float edge = uHeight + 0.1 * sin(uv.x * 4.0 + t + fi);
    float curtain = smoothstep(edge - 0.4, edge, yOffset + n * 0.3);
    curtain *= smoothstep(edge + 0.6, edge, yOffset);
    
    vec3 pal = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.3, 0.7, 0.8) + fi * 0.15 + n * 0.2 + vec3(0.0, 0.33, 0.67)));
    col += curtain * pal * (1.2 + audioBoost * 1.5);
  }

  col *= uIntensity;
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
