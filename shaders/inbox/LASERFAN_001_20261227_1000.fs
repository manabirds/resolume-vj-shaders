/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical bottom-edge emitter banks slice razor-thin laser fans upward in counter-sweeping scissor arcs, igniting crisp diamond flares strictly at shifting overhead beam intersections.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uEmitterCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uFanSpread",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "uBeamDensity",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 14.0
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
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    
    float t = mod(TIME * uSpeed, 8.0);
    vec2 p = vec2(abs(uv.x), uv.y + 0.5);
    
    float audioMod = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 >= uEmitterCount) continue;
        float fi = float(i);
        float emitterX = 0.2 + fi * 0.25;
        vec2 emitter = vec2(emitterX, 0.0);
        vec2 dir = p - emitter;
        float ang = atan(dir.x, dir.y);
        
        float beam = sin(ang * uBeamDensity + t * (fi + 1.0)) * 0.5 + 0.5;
        beam = pow(beam, 4.0) / (length(dir) + 0.2);
        
        col += vec3(0.0, 1.0, 0.6) * beam * (0.8 + audioMod);
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
