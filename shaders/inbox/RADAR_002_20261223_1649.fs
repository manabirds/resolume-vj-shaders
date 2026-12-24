/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar Radar Sweep with HUD rings and reactive blips",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  if (theta < 0.0) theta += TWO_PI;

  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float rot = mod(t + phase * TWO_PI, TWO_PI);
  float aud = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  float ringGrid = abs(fract(r * uRings - 0.5) - 0.5) / max(fwidth(r * uRings), 0.001);
  float rings = smoothstep(1.5, 0.0, ringGrid) * 0.45;
  rings += smoothstep(0.006, 0.0, abs(r - 0.48)) * 0.8;

  float crosshair = smoothstep(0.0025, 0.0, abs(uv.x)) + smoothstep(0.0025, 0.0, abs(uv.y));
  crosshair *= step(r, 0.48) * 0.4;

  float dTheta = mod(rot - theta + TWO_PI, TWO_PI);
  float sweep = exp(-uSweepFade * dTheta) * step(r, 0.48);
  float beam = smoothstep(0.02, 0.0, dTheta) * step(r, 0.48) * 1.5;

  vec3 beamCol = hsv2rgb(vec3(0.5 + hueShift, 0.9, 1.0));
  col += (rings + crosshair) * beamCol * 0.7;
  col += sweep * beamCol * 0.9 + beam * vec3(0.8, 1.0, 1.0);

  for (int i = 0; i < 8; i++) {
    if (float(i) >= uBlipCount) continue;
    float fi = float(i) + 1.0;
    float bAng = fract(fi * 0.618033 + 0.1) * TWO_PI;
    float bDist = 0.12 + fract(fi * 0.381966) * 0.32;
    vec2 bPos = vec2(cos(bAng), sin(bAng)) * bDist;
    float d = length(uv - bPos);
    float blipPhase = mod(rot - bAng + TWO_PI, TWO_PI);
    float blipLife = exp(-blipPhase * 3.0);
    float blip = smoothstep(0.015, 0.0, d) * blipLife * (1.2 + 2.0 * aud);
    col += blip * vec3(0.7, 1.0, 0.9);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
