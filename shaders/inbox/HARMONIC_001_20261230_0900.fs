/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Thin glowing harmonic strings span horizontally across pure obsidian space, rippling independently in complex overtone standing waves whenever bass, mid, or treble impulses pluck them taut.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0,
      "MAX": 4
    },
    {
      "NAME": "strings",
      "TYPE": "float",
      "DEFAULT": 10,
      "MIN": 4,
      "MAX": 16
    },
    {
      "NAME": "harmonics",
      "TYPE": "float",
      "DEFAULT": 3,
      "MIN": 1,
      "MAX": 8
    },
    {
      "NAME": "amplitude",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.01,
      "MAX": 0.16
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
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float aLow = shapeAudio(audioLow);
    float aMid = shapeAudio(audioMid);
    float aHigh = shapeAudio(audioHigh);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= strings) continue;
        float fi = float(i);
        float yOffset = (fi - strings * 0.5) * 0.05;
        
        float audioMod = (fi < 5.0) ? aLow : ((fi < 11.0) ? aMid : aHigh);
        float wave = sin(uv.x * 3.14159 * (harmonics + fi) + t * (1.0 + fi * 0.2)) * amplitude * (1.0 + audioMod * 3.0);
        
        float d = abs(uv.y - yOffset - wave);
        float line = smoothstep(0.008, 0.001, d);
        
        vec3 colorTint = mix(vec3(0.1, 0.8, 1.0), vec3(0.9, 0.2, 0.8), fi / 16.0);
        col += colorTint * line;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
