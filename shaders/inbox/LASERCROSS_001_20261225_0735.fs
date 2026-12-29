/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing stage laser beams on pure pitch-black background.",
  "VSN": "1.0",
  "CATEGORIES": ["LASERCROSS", "Source"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.002,
      "MAX": 0.05
    },
    {
      "NAME": "uSweepAmp",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uBeamWidth",
      "TYPE": "float",
      "DEFAULT": 0.005,
      "MIN": 0.001,
      "MAX": 0.02
    },
    {
      "NAME": "uEmitterSpread",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
precision mediump float;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;

    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float st = sin(t);
    float ct = cos(t);

    vec3 col = vec3(0.0);
    const int NUM_BEAMS = 6;
    for (int i = 0; i < NUM_BEAMS; i++) {
        float fi = float(i);
        float angle = (fi / float(NUM_BEAMS)) * 3.14159 + st * uEmitterSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        
        float d = abs(dot(uv, vec2(-dir.y, dir.x))) + sin(t * 2.0 + fi) * 0.1 * uSweepAmp;
        float intensity = uBeamWidth / (d * d + uGlow);
        
        vec3 beamCol = vec3(
            sin(fi + t) * 0.5 + 0.5,
            cos(fi * 0.5) * 0.5 + 0.5,
            1.0
        );
        col += beamCol * intensity * 0.15;
    }

    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 1.5);
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}
