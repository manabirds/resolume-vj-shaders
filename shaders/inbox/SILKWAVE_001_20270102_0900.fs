/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Dozens of razor-thin parallel platinum-white, ice-cyan, and sapphire threads span horizontally across pure black darkness, vibrating through delicate standing-wave nodes lit by gliding crystalline resonance pulses.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0,
      "MAX": 2
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0,
      "MAX": 1.5
    },
    {
      "NAME": "waveAmp",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.1,
      "MAX": 1
    },
    {
      "NAME": "phaseSpread",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0.2,
      "MAX": 3
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0,
      "MAX": 2
    },
    {
      "NAME": "audioLow",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "audioMid",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "alphaMode",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 1
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(audioMid, 0.0, 1.0), 2.5) + pow(clamp(audioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for (int i = 0; i < 16; i++) {
        float fi = float(i) - 8.0;
        float yOffset = fi * 0.05 * scale;
        float wave = sin(uv.x * twist + t + fi * phaseSpread) * waveAmp;
        float dist = abs(uv.y - yOffset - wave);
        float line = smoothstep(0.005, 0.001, dist) * (1.0 + audioMod);
        vec3 threadCol = mix(vec3(0.8, 0.9, 1.0), vec3(0.1, 0.6, 1.0), float(i) / 16.0);
        col += threadCol * line * glow;
    }
    col /= (1.0 + col);
    float edgeFade = smoothstep(1.0, 0.85, abs(uv.x));
    col *= edgeFade;
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * alphaMode * edgeFade;
    gl_FragColor = vec4(col, alpha);
}
