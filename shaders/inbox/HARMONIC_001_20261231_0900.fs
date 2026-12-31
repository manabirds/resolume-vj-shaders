/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Taut horizontal strings span a wide pitch-black stage space, vibrating into multi-node harmonic standing waves driven by distinct frequency envelopes with crisp glowing antinodes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float aspect = RENDERSIZE.x / RENDERSIZE.y;
  float xNorm = clamp((uv.x / (aspect * 0.5)) * 0.5 + 0.5, 0.0, 1.0);

  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bLow = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float bMid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  float bHigh = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

  vec3 accumCol = vec3(0.0);
  float sideFade = smoothstep(0.5 * aspect, 0.35 * aspect, abs(uv.x));

  for (int i = 0; i < 16; i++) {
    if (float(i) >= uStrings) break;
    float fi = float(i);
    float normIdx = fi / max(uStrings - 1.0, 1.0);
    float yBase = (normIdx - 0.5) * 0.75;

    float bandGain = (fi < 4.0) ? (1.0 + bLow * 2.2) :
                     (fi < 9.0) ? (1.0 + bMid * 2.5) : (1.0 + bHigh * 3.0);

    float mode = 1.0 + mod(fi, uHarmonics);
    float envelope = sin(3.14159265 * xNorm);
    float wave = envelope * sin(mode * 3.14159265 * xNorm) * sin(tLoop * (2.0 + mode * 0.8) + fi * 1.1);
    float yStr = yBase + wave * uAmplitude * bandGain;

    float d = abs(uv.y - yStr);
    float core = 0.002 / max(d, 0.0005);
    float halo = exp(-d * 80.0) * 0.7;

    vec3 sCol = 0.5 + 0.5 * cos(vec3(0.0, 0.35, 0.75) * 6.283 + normIdx * 1.5 + hueShift * 6.283);
    accumCol += (sCol * halo + vec3(1.0) * core * 0.4) * bandGain * sideFade;
  }

  accumCol = accumCol / (1.0 + accumCol);
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
