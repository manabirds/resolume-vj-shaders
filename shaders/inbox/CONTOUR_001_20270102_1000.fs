/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fine anti-aliased topographic contour slices sculpt towering invisible canyon ridges viewed from a sweeping oblique angle over pure black, briefly ignited tier by tier as luminous altitude waves pass upward.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLevels",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uTilt",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 0.8
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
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
  vec2 shift = vec2(100.0);
  mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
  for (int i = 0; i < 4; ++i) {
    v += a * noise(p);
    p = rot * p * 2.0 + shift;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.25, 8.0) / 8.0 * 6.2831853;
  
  // Perspective tilt
  uv.y += uTilt;
  vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
  
  float h = fbm(p);
  float audioKick = shapeAudio(uAudioMid);
  h += audioKick * 0.15;
  
  float scaledH = h * uLevels;
  float dz = abs(fract(scaledH - 0.5) - 0.5) / max(fwidth(scaledH), 0.0001);
  float line = smoothstep(1.2, 0.1, dz);
  
  vec3 colLow = vec3(0.0, 0.7, 0.9);
  vec3 colHigh = vec3(1.0, 0.8, 0.2);
  vec3 col = mix(colLow, colHigh, clamp(h, 0.0, 1.0)) * line;
  
  col *= (0.5 + 0.5 * smoothstep(-0.5, 0.5, uv.y));
  
  float luma = dot(col, vec2(0.299, 0.587));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  
  gl_FragColor = vec4(col, alpha);
}
