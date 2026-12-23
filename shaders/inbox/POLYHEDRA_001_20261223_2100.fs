/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids laser projection with high-contrast glowing edges.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "uRotSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.002,
      "MAX": 0.03
    },
    {
      "NAME": "uVertexFlare",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.01,
      "MAX": 0.15
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioKick = shapeAudio(uAudioLow);

  float c = cos(t * uRotSpeed), s = sin(t * uRotSpeed);
  mat2 rot = mat2(c, -s, s, c);
  uv = rot * uv;

  vec3 col = vec3(0.0);
  
  // Simulated 3D wireframe projection (octagon / hexagon approximation)
  float d = 1e5;
  float r = 0.6 + 0.1 * audioKick;
  for (int i = 0; i < 6; i++) {
    float fi = float(i) * 1.04719755;
    float ni = (float(i) + 1.0) * 1.04719755;
    vec2 p1 = vec2(cos(fi), sin(fi)) * r;
    vec2 p2 = vec2(cos(ni), sin(ni)) * r;
    d = min(d, sdSegment(uv, p1, p2));
    d = min(d, sdSegment(uv, p1 * 0.5, p2 * 0.5));
  }

  float line = uLineWidth / max(fwidth(d), 1e-4);
  float glow = smoothstep(0.05, 0.0, d) * uGlow;
  float core = smoothstep(uLineWidth * 2.0, 0.0, d);
  
  col += vec3(0.0, 0.8, 1.0) * (glow + core * 2.0);
  col += vec3(0.8, 0.2, 1.0) * glow * 0.5;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
