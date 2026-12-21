/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical Concert Laser Fan & High-Energy Emitters",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  float audioPulse = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5) * 2.0;

  vec2 symUV = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 4; i++) {
    if (float(i) * 2.0 >= uEmitterCount) break;
    float fi = float(i);
    vec2 emitter = vec2(fi * 0.18 + 0.05, -0.5);
    vec2 dir = symUV - emitter;
    float dist = length(dir);
    float angle = atan(dir.x, dir.y);

    float swing = sin(t * 1.5 + fi * 1.2) * (uFanSpread * 0.45);
    float fanPattern = cos((angle + swing) * uBeamDensity);
    float beamSharp = pow(max(fanPattern, 0.0), 24.0);

    // Exponential vertical falloff
    float verticalFade = exp(-dist * 1.4);
    float emitterGlow = 0.003 / (dist * dist + 0.002);

    vec3 beamCol = mix(primaryColor.rgb, vec3(0.2, 0.7, 1.0), fi * 0.25);
    vec3 c = mix(beamCol, vec3(1.0), beamSharp * 0.6);
    col += c * (beamSharp * 2.0 * verticalFade + emitterGlow) * (1.0 + audioPulse);
  }

  // Black floor cut
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
