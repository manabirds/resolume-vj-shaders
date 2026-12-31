/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "An airy ribbon of razor-thin parallel harmonic silk filaments sweeps cleanly edge to edge across wide pitch blackness, undulating in sleek shimmering waves with platinum-bright crest highlights. [Layer3 / Blend: Add or Screen]",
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
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 15.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.002,
      "MAX": 0.03
    },
    {
      "NAME": "uWaveAmp",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.05,
      "MAX": 0.5
    },
    {
      "NAME": "uPhaseSpread",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 4.0
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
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
  ],
  "CREDIT": "Expert VJ Programmer",
  "TYPE": "FF_SOURCE"
}*/
precision mediump float;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
};

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = 1.0 + 0.4 * shapeAudio(uAudioLow) + 0.3 * shapeAudio(uAudioMid);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 16; i++) {
        float fi = float(i) - 8.0;
        float offset = fi * 0.015 * uPhaseSpread;
        float wave = uWaveAmp * audioMod * sin(uv.x * uScale + t * uTwist + offset);
        float d = abs(uv.y - wave);
        
        vec3 threadColor = mix(
            vec3(0.7, 0.9, 1.0),
            vec3(0.2, 0.6, 1.0),
            fract(fi * 0.12 + 0.5)
        );
        col += threadColor * (uGlow / (d + 0.0005)) * 0.12;
    }
    
    col *= smoothstep(0.8, 0.5, abs(uv.x));
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
