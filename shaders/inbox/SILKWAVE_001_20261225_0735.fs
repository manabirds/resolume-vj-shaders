/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Elegant horizontal bundle of razor-thin parallel silk filament threads.",
  "VSN": "1.0",
  "CATEGORIES": ["SILKWAVE", "Source"],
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
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.03
    },
    {
      "NAME": "uWaveAmp",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.05,
      "MAX": 0.8
    },
    {
      "NAME": "uPhaseSpread",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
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

    vec3 col = vec3(0.0);
    const int NUM_THREADS = 16;
    for (int i = 0; i < NUM_THREADS; i++) {
        float fi = float(i) - 8.0;
        float phaseOffset = fi * uPhaseSpread;
        float yWave = sin(uv.x * uTwist + t + phaseOffset) * uWaveAmp * (1.0 + float(i)*0.02);
        float d = abs(uv.y - yWave + (fi * 0.03));
        
        float intensity = uGlow / (d + 0.001);
        vec3 threadCol = mix(vec3(0.8, 0.9, 1.0), vec3(0.2, 0.6, 1.0), float(i)/16.0);
        col += threadCol * intensity * 0.05;
    }

    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioMod * 2.0);
    col = (1.0 - exp(-col * 1.3));

    float edgeFade = smoothstep(1.2, 0.8, abs(uv.x));
    col *= edgeFade;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}
