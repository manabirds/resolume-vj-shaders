/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Faceted crystal fracture with diamond sparkles and chromatic dispersion",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - 1.0, 0.0, 1.0), c.y);
}

float facet(vec2 p, float t, float off) {
  vec2 uv = p * uScale;
  float v = 0.0;
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = fi * 1.04719 + t * 0.2 + off;
    vec2 n = vec2(cos(ang), sin(ang));
    v += abs(dot(uv, n));
    uv = abs(uv) * 1.15 - vec2(0.3, 0.2);
  }
  return fract(v);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float aud = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

  float fR = facet(uv, t, -uDispersion);
  float fG = facet(uv, t, 0.0);
  float fB = facet(uv, t, uDispersion);

  vec3 normalR = normalize(vec3(dFdx(fR), dFdy(fR), 0.08));
  vec3 normalG = normalize(vec3(dFdx(fG), dFdy(fG), 0.08));
  vec3 normalB = normalize(vec3(dFdx(fB), dFdy(fB), 0.08));

  vec3 light = normalize(vec3(cos(t), sin(t), 0.8));
  float spR = pow(max(dot(normalR, light), 0.0), 32.0) * uSparkle;
  float spG = pow(max(dot(normalG, light), 0.0), 32.0) * uSparkle;
  float spB = pow(max(dot(normalB, light), 0.0), 32.0) * uSparkle;

  vec3 prism = vec3(fR + spR, fG + spG, fB + spB);
  prism += vec3(spR, spG, spB) * (2.0 + 4.0 * aud);

  vec3 tint = hsv2rgb(vec3(0.6 + hueShift, 0.8, 1.0));
  vec3 col = prism * tint * 0.85;
  col = col / (1.0 + col * 0.6);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
