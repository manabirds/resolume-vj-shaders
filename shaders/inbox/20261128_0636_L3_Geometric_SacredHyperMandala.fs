/*{
  "DESCRIPTION": "Sacred geometry infinite polygonal tunnel and glowing wireframe mandala for Layer 3 overlays.",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Sacred Geometry"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": -2.0, "MAX": 2.0 }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot(float a) {
  float s = sin(a);
  float c = cos(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdPoly(vec2 p, float r, float n) {
  float a = atan(p.y, p.x) + PI / n;
  float seg = TAU / n;
  a = mod(a, seg) - seg * 0.5;
  return cos(a) * length(p) - r * cos(seg * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float t = TIME * speed;
  float n = floor(symmetry + 0.5);

  uv *= 1.0 - 0.12 * pulse;
  vec3 col = vec3(0.0);
  float vig = smoothstep(1.15, 0.22, r);

  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float z = fract(fi * 0.1 - t * 0.25 * tunnelDepth);
    float scale = mix(2.4, 0.08, pow(z, 1.35));
    float fade = smoothstep(0.0, 0.22, z) * smoothstep(1.0, 0.72, z);

    vec2 p = uv / max(scale, 0.02);
    p *= rot(t * 0.18 + fi * 0.15 * twist + z * twist * 1.5);

    float dPoly = abs(sdPoly(p, 0.55, n));
    float dStar = abs(sdPoly(p * rot(PI / n), 0.55 * cos(PI / n), n));
    float dRing = abs(length(p) - 0.55);
    float spoke = abs(sin(atan(p.y, p.x) * n * 0.5)) * length(p);
    spoke += smoothstep(0.54, 0.57, length(p));

    float wire = min(min(dPoly, dStar), min(dRing * 1.4, spoke * 0.75));
    float thick = 0.0055 * lineGlow * (1.0 + 0.8 * pulse);
    float glow = pow(clamp(thick / (wire + 0.0025), 0.0, 3.0), 1.35);

    float hue = fract(hueShift + z * 0.45 + fi * 0.04 + t * 0.03);
    vec3 layerCol = hsv2rgb(vec3(hue, 0.78, 1.0));
    col += layerCol * glow * fade * 0.34;
  }

  float centerCore = (0.011 * lineGlow * (1.0 + pulse)) / (r + 0.022);
  col += hsv2rgb(vec3(fract(hueShift + 0.12), 0.55, 1.0)) * pow(centerCore, 1.4) * 0.5;
  col *= vig;
  col = max(col - 0.015, 0.0);

  float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
  gl_FragColor = vec4(col, luma);
}
