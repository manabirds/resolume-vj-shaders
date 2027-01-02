/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp branching plasma discharge arcs fork erratically across wide pitch-black darkness, flashing hot incandescent nodes where ionized tendrils split and fade swiftly back into stark negative space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
    mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x),
    f.y
  );
}

float ridgedFbm(vec2 p) {
  float val = 0.0;
  float amp = 0.6;
  float freq = 1.0;
  for (int i = 0; i < 4; i++) {
    val += amp * (1.0 - abs(noise(p * freq) * 2.0 - 1.0));
    freq *= 2.1;
    amp *= 0.48;
  }
  return val;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  float highPulse = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  // Radial symmetry fold
  float a = atan(uv.y, uv.x);
  float r = length(uv);
  float sector = TWO_PI / uSymmetry;
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);
  vec2 foldedP = vec2(cos(a), sin(a)) * r * uScale;

  vec2 warp = vec2(sin(t + foldedP.y * 1.5), cos(t - foldedP.x * 1.5)) * 0.4;
  float f = ridgedFbm(foldedP + warp + vec2(t * 0.3, -t * 0.2));
  f = pow(f, uTightness * (1.0 - 0.3 * highPulse));

  float core = smoothstep(0.04, 0.001, abs(f - 0.7));
  float glow = 0.004 / (abs(f - 0.7) + 0.005);

  vec3 arcColor = mix(vec3(0.1, 0.5, 1.0), vec3(0.9, 0.3, 1.0), sin(r * 8.0 - t) * 0.5 + 0.5);
  vec3 col = arcColor * glow * 1.8 + vec3(1.0) * core * (1.5 + 2.0 * highPulse);

  col *= smoothstep(0.05, 0.18, r); // Center clean
  col = col / (1.0 + col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
