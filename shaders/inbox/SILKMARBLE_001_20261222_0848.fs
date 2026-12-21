/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Flowing Silk & Opal Marble Double-Stage Domain Warping",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

mat2 rot2D(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = sin(dot(i, vec2(12.9898, 78.233)));
  float b = sin(dot(i + vec2(1.0, 0.0), vec2(12.9898, 78.233)));
  float c = sin(dot(i + vec2(0.0, 1.0), vec2(12.9898, 78.233)));
  float d = sin(dot(i + vec2(1.0, 1.0), vec2(12.9898, 78.233)));
  return mix(mix(fract(a * 43758.5453), fract(b * 43758.5453), u.x),
             mix(fract(c * 43758.5453), fract(d * 43758.5453), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0, amp = 0.5;
  mat2 m = rot2D(0.5);
  for (int i = 0; i < 4; i++) {
    v += amp * noise(p);
    p = m * p * 2.02;
    amp *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  vec2 tCirc = vec2(cos(t), sin(t));
  float audioBoost = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.8;

  vec2 p = uv * uScale;
  // 2-Stage Domain Warping
  vec2 q = vec2(fbm(p + tCirc * 0.5), fbm(p + vec2(5.2, 1.3) - tCirc * 0.3));
  vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + tCirc.yx * 0.4),
                fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - tCirc.xy * 0.4));
  float f = fbm(p + r);

  // Cosine Opal Palette
  vec3 col = 0.5 + 0.5 * cos(TWO_PI * (f * 0.8 + vec3(0.0, 0.33, 0.67) + length(q) * 0.3));
  col = mix(col, vec3(0.1, 0.9, 0.85), clamp(length(r) * 0.5, 0.0, 1.0));

  // Pseudo-specular sheen
  float sheen = pow(f, 3.0) * uSheen * (1.0 + audioBoost);
  col += vec3(0.9, 0.95, 1.0) * sheen;

  gl_FragColor = vec4(col, 1.0);
}
