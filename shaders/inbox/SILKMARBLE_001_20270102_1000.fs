/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Luminous folds of translucent silk and opalescent marble sweep edge to edge through dual-stage domain warping, revealing delicate pearlescent mineral veins shimmering with soft anisotropic luster along every curling ridge.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uWarpDepth",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 3.5
    },
    {
      "NAME": "uSheen",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 3.0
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash(i);
  float b = hash(i + vec2(1.0, 0.0));
  float c = hash(i + vec2(0.0, 1.0));
  float d = hash(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
  for (int i = 0; i < 4; ++i) {
    v += a * noise(p);
    p = rot * p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.2, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  vec2 motion = vec2(cos(t), sin(t)) * 0.3;
  
  vec2 q = vec2(fbm(p + motion), fbm(p + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + motion * 0.5), fbm(p + uWarpDepth * q + vec2(8.3, 2.8)));
  float f = fbm(p + r);
  
  float audioKick = shapeAudio(uAudioLow);
  f += audioKick * 0.1;
  
  vec3 col = vec3(0.05, 0.02, 0.15);
  col = mix(col, vec3(0.1, 0.3, 0.6), clamp(q.x, 0.0, 1.0));
  col = mix(col, vec3(0.7, 0.3, 0.8), clamp(r.y, 0.0, 1.0));
  col = mix(col, vec3(0.9, 0.9, 1.0), clamp(f * f, 0.0, 1.0));
  
  float sheen = pow(clamp(1.0 - abs(f - 0.5) * 2.0, 0.0, 1.0), 3.0) * uSheen;
  col += vec3(0.6, 0.8, 1.0) * sheen;
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
