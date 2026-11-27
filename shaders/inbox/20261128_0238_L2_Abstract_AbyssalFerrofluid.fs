/*{
  "DESCRIPTION": "Bioluminescent organic ferrofluid and liquid caustics visual for Layer 2 backgrounds.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "bioluminescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(vec3 p) {
  p = fract(p * vec3(443.897, 441.423, 437.195));
  p += dot(p, p.yxz + 19.19);
  return fract((p.x + p.y) * p.z);
}

float noise(vec3 p) {
  vec3 i = floor(p);
  vec3 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(mix(hash(i + vec3(0,0,0)), hash(i + vec3(1,0,0)), f.x),
        mix(hash(i + vec3(0,1,0)), hash(i + vec3(1,1,0)), f.x), f.y),
    mix(mix(hash(i + vec3(0,0,1)), hash(i + vec3(1,0,1)), f.x),
        mix(hash(i + vec3(0,1,1)), hash(i + vec3(1,1,1)), f.x), f.y), f.z);
}

float map(vec3 p, float t) {
  vec3 q = p;
  float n = 0.0;
  float amp = 0.5;
  for (int i = 0; i < 4; i++) {
    n += amp * noise(q + t * 0.15);
    q = q * 2.02 + vec3(n * 0.4, n * 0.2, n * 0.3);
    amp *= 0.5;
  }
  return n;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.5;

  vec3 p = vec3(uv * (3.0 / viscosity), t * 0.2);
  float d1 = map(p, t);
  float d2 = map(p + vec3(d1 * distortion, d1 * distortion, t * 0.1), t);

  float pattern = sin(d2 * 10.0 + pulse * 6.28318) * 0.5 + 0.5;
  pattern = pow(pattern, 3.0);

  float edgeGlow = pow(d1, 2.2) * bioluminescence;
  float liquid = pattern * bioluminescence + edgeGlow * 0.6;

  float baseHue = 0.52 + hueShift;
  vec3 col1 = hsv2rgb(vec3(mod(baseHue, 1.0), 0.8, liquid * 1.3));
  vec3 col2 = hsv2rgb(vec3(mod(baseHue + 0.2, 1.0), 0.85, edgeGlow * 1.6));
  vec3 darkBg = hsv2rgb(vec3(mod(baseHue - 0.12, 1.0), 0.9, 0.04));

  vec3 finalColor = mix(darkBg, col1 + col2, clamp(liquid * 1.4, 0.0, 1.0));

  float dist = length(uv);
  finalColor *= smoothstep(1.6, 0.2, dist * 0.7);

  gl_FragColor = vec4(finalColor, 1.0);
}