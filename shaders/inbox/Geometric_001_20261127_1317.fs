/*{
  "DESCRIPTION": "Astral Lotus Tunnel - Sacred geometry and kaleidoscopic mandala infinite tunnel for Trance Layer 4",
  "CREDIT": "VJ Shader Architect",
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Generator",
    "Psychedelic",
    "Trance"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "symmetry",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "warp",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "tunnelDepth",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 2.0
    }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2D(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdPolygon(vec2 p, float r, float n) {
  vec2 sp = p + vec2(0.00001, 0.0);
  float a = atan(sp.y, sp.x) + PI;
  float seg = TAU / max(n, 3.0);
  float d = cos(floor(0.5 + a / seg) * seg - a) * length(p);
  return d - r;
}

vec2 kaleido(vec2 p, float n) {
  vec2 sp = p + vec2(0.00001, 0.0);
  float seg = TAU / max(n, 2.0);
  float a = atan(sp.y, sp.x);
  a = mod(a, seg);
  a = abs(a - seg * 0.5);
  return vec2(cos(a), sin(a)) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  float zoom = 1.0 + 0.16 * pulse * sin(t * 2.0);
  uv *= zoom;

  float r = length(uv);
  vec2 twisted = rot2D(warp * 0.6 * sin(r * 3.0 - t) + t * 0.15) * uv;
  float sym = floor(symmetry + 0.5);

  vec3 col = vec3(0.0);

  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float z = fract(fi * 0.1 + t * 0.35 * tunnelDepth);
    float depthScale = mix(7.5, 0.15, z);
    float fade = smoothstep(0.0, 0.2, z) * smoothstep(1.0, 0.7, z);

    vec2 p = twisted * depthScale;
    p = rot2D(fi * 0.28 + t * 0.25 * (mod(fi, 2.0) * 2.0 - 1.0)) * p;

    vec2 kp = kaleido(p, sym);

    float polyDist = abs(sdPolygon(p, 0.72, sym));
    float petalDist = abs(length(kp - vec2(0.45, 0.0)) - 0.32);
    float ringDist = abs(length(p) - 0.52);

    float wire1 = 0.012 / (polyDist + 0.008);
    float wire2 = 0.009 / (petalDist + 0.009);
    float wire3 = 0.007 / (ringDist + 0.012);

    float layerGlow = (wire1 + wire2 * 0.85 + wire3 * 0.6) * fade;
    layerGlow *= (0.75 + 0.55 * pulse);

    float hue = fract(hueShift + fi * 0.08 + z * 0.35 - t * 0.05);
    vec3 layerCol = hsv2rgb(vec3(hue, 0.82, 1.0));

    col += layerCol * layerGlow * 0.22 * glow;
  }

  vec2 coreUV = kaleido(rot2D(-t * 0.2) * uv, sym);
  float rays = abs(sin(coreUV.y * 12.0 + r * 8.0 - t * 2.0));
  float rayMask = exp(-r * 2.4) * (0.04 / (rays + 0.04));
  vec3 coreCol = hsv2rgb(vec3(fract(hueShift + 0.55 + r * 0.3), 0.75, 1.0));
  col += coreCol * rayMask * 0.45 * glow * (0.6 + 0.6 * pulse);

  float star = 0.015 / (abs(r - 0.04 * (1.0 + 0.5 * pulse)) + 0.01);
  col += vec3(0.95, 0.98, 1.0) * star * 0.25 * glow;

  float vig = smoothstep(1.35, 0.15, r);
  col *= (0.35 + 0.65 * vig);

  col = col / (1.0 + col * 0.45);
  col = pow(clamp(col, 0.0, 1.0), vec3(0.95));

  float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
  gl_FragColor = vec4(col, luma);
}
