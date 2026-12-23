/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp sweeping laser scan beams and volumetric streaks",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float aud = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uBeamCount) continue;
    float fi = float(i);
    float angle = sin(t + fi * 0.8) * uSpread + (fi / uBeamCount - 0.5) * 1.2;
    vec2 dir = vec2(cos(angle), sin(angle));
    float dist = abs(dot(uv, vec2(-dir.y, dir.x)));
    float core = exp(-dist * uSharpness * 3.5);
    float bloom = exp(-dist * uSharpness * 0.45) * 0.4;
    float intensity = (core + bloom) * (1.0 + aud * 2.0);
    vec3 bTint = hsv2rgb(vec3(fract(0.85 + fi * 0.06 + hueShift), 0.9, 1.0));
    col += intensity * bTint;
  }

  col = col / (1.0 + col * 0.6);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
