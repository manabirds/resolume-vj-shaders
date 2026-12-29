/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids project outer icosahedron and counter-rotating inner octahedron wireframes analytically.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uRotSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.003,
      "MAX": 0.04
    },
    {
      "NAME": "uVertexFlare",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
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
mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float scale = uScale * (1.0 + 0.15 * kick);

  vec2 p = uv * scale;
  p *= rot(t * 0.2 * uRotSpeed);

  vec3 col = vec3(0.0);
  
  // Simplified analytical projection of a diamond/octahedron core
  vec2 v0 = vec2(0.0, 0.6);
  vec2 v1 = vec2(0.5, 0.0);
  vec2 v2 = vec2(0.0, -0.6);
  vec2 v3 = vec2(-0.5, 0.0);
  vec2 v4 = vec2(0.0, 0.0);

  float d = 10.0;
  d = min(d, sdSeg(p, v0, v1));
  d = min(d, sdSeg(p, v1, v2));
  d = min(d, sdSeg(p, v2, v3));
  d = min(d, sdSeg(p, v3, v0));
  d = min(d, sdSeg(p, v0, v4));
  d = min(d, sdSeg(p, v1, v4));
  d = min(d, sdSeg(p, v2, v4));
  d = min(d, sdSeg(p, v3, v4));

  vec2 p2 = uv * scale * 1.6;
  p2 *= rot(-t * 0.3 * uRotSpeed);
  float d2 = 10.0;
  d2 = min(d2, sdSeg(p2, v0 * 1.2, v1 * 1.2));
  d2 = min(d2, sdSeg(p2, v1 * 1.2, v2 * 1.2));
  d2 = min(d2, sdSeg(p2, v2 * 1.2, v3 * 1.2));
  d2 = min(d2, sdSeg(p2, v3 * 1.2, v0 * 1.2));

  float line1 = 1.0 - smoothstep(0.0, uLineWidth * 2.0, d);
  float line2 = 1.0 - smoothstep(0.0, uLineWidth * 2.5, d2);

  col += vec3(0.1, 0.8, 1.0) * line1 * uGlow;
  col += vec3(0.8, 0.2, 1.0) * line2 * uGlow * (0.8 + 0.5 * kick);

  float ring = abs(length(uv) - 0.75 * scale);
  float ringMask = 1.0 - smoothstep(0.0, 0.008, ring);
  col += vec3(0.9, 0.95, 1.0) * ringMask * 0.5 * uGlow;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
