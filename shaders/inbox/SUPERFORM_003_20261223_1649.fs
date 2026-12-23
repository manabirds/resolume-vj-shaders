/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Gielis Superformula geometric emblem on pure pitch-black",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - 1.0, 0.0, 1.0), c.y);
}

float gielisR(float theta, float m, float n1, float n2, float n3) {
  float t = m * theta / 4.0;
  float c = pow(abs(cos(t)), n2);
  float s = pow(abs(sin(t)), n3);
  return pow(c + s, -1.0 / n1);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float aud = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  float theta = atan(uv.y, uv.x) + t * 0.15;
  float r = length(uv) * uScale;
  float morph = sin(t) * 0.5 + 0.5;
  float n1 = mix(1.0, 4.0, morph) * uMorph;
  float rTarget = gielisR(theta, uLobes, n1, 1.0, 1.0);

  vec3 col = vec3(0.0);
  for (int i = 1; i <= 10; i++) {
    if (float(i) > uLayers) continue;
    float fi = float(i);
    float scaleLayer = (0.2 + fi * 0.15) * (1.0 + aud * 0.2);
    float d = abs(r - rTarget * scaleLayer);
    float line = smoothstep(1.5, 0.0, d / max(fwidth(d), 0.001));
    float glow = 0.004 / (d + 0.005);
    vec3 c = hsv2rgb(vec3(0.55 + fi * 0.06 + hueShift, 0.8, 1.0));
    col += (line + glow * 0.7) * c * uGlow;
  }

  col = col / (1.0 + col * 0.6);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
