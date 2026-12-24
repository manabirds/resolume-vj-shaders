/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 3D Folded fractal octahedron matrix with metallic edge lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uIterations", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 1.1, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - 1.0, 0.0, 1.0), c.y);
}

float map(vec3 p, float t) {
  vec3 v = p;
  float scale = 1.0;
  for (int i = 0; i < 7; i++) {
    if (float(i) >= uIterations) continue;
    v = abs(v);
    if (v.x < v.y) v.xy = v.yx;
    if (v.x < v.z) v.xz = v.zx;
    if (v.y < v.z) v.yz = v.zy;
    v = v * uScale - vec3(0.9, 1.1, 0.7) * (uScale - 1.0);
    scale *= uScale;
  }
  return (length(v) - 0.25) / scale;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float aud = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  vec3 ro = vec3(cos(t * 0.5) * 3.2, sin(t * 0.3) * 1.5, sin(t * 0.5) * 3.2);
  vec3 ta = vec3(0.0);
  vec3 ww = normalize(ta - ro);
  vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
  vec3 vv = cross(uu, ww);
  vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.6 * ww);

  float dist = 0.0;
  float d = 0.0;
  float glow = 0.0;
  for (int i = 0; i < 36; i++) {
    vec3 p = ro + rd * dist;
    d = map(p, t);
    glow += exp(-max(d, 0.0) * 12.0);
    dist += max(d * 0.65, 0.015);
    if (dist > 7.0 || d < 0.002) break;
  }

  vec3 col = primaryColor.rgb * glow * 0.05 * uGlow * (1.0 + aud * 1.5);
  col += hsv2rgb(vec3(hueShift + dist * 0.15, 0.8, 1.0)) * glow * 0.02;
  col = col / (1.0 + col * 0.7);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
