/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching Plasma Filaments & Arc Discharge",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float snoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  vec2 tCirc = vec2(cos(loopTau), sin(loopTau));

  // Radial symmetry
  float radAngle = atan(uv.y, uv.x);
  float r = length(uv);
  float symSector = 6.2831853 / floor(max(uSymmetry, 1.0));
  radAngle = abs(mod(radAngle, symSector) - symSector * 0.5);
  vec2 p = vec2(cos(radAngle), sin(radAngle)) * r * uScale;

  // Domain warped ridged multifractal
  float highReact = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);
  vec2 warp = vec2(snoise(p + tCirc), snoise(p - tCirc * 1.5));
  vec2 q = p + warp * (1.2 + highReact * 0.8);

  float f = 0.0;
  float amp = 1.0;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    float n = snoise(q + tCirc * float(i + 1) * 0.4);
    float ridge = 1.0 - abs(n * 2.0 - 1.0);
    f += pow(ridge, uTightness * 0.4) * amp;
    q = rot * q * 2.05;
    amp *= 0.52;
  }

  float core = pow(f * 0.8, uTightness * 0.25);
  vec3 arcColor = mix(vec3(0.05, 0.6, 1.0), vec3(0.7, 0.2, 1.0), sin(r * 8.0 - loopTau) * 0.5 + 0.5);
  vec3 col = arcColor * core * 2.2 + vec3(1.0, 1.0, 1.0) * pow(core, 2.5) * 1.5;
  col *= (1.0 + highReact * 1.8);

  // ACES Tone mapping & black floor clip
  col = (col * (2.51 * col + 0.03)) / (col * (2.4 * col + 0.59) + 0.14);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
