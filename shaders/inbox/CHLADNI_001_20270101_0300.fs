/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Complex Chladni 2D standing-wave resonance filaments form intricate nodal patterns across a pure black background with optimized negative space for overlays.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uModeN",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uModeM",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.005,
      "MAX": 0.1
    },
    {
      "NAME": "uAudioSub",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = pow(clamp(audioBass + uAudioSub, 0.0, 1.0), 2.5);
    
    vec2 p = uv * (3.0 * uScale);
    float n = uModeN + sin(t) * 0.5;
    float m = uModeM + cos(t) * 0.5;
    
    float a = 1.0;
    float b = 1.0;
    float f = a * sin(n * 3.14159265 * p.x / 2.0) * sin(m * 3.14159265 * p.y / 2.0) 
            + b * sin(m * 3.14159265 * p.x / 2.0) * sin(n * 3.14159265 * p.y / 2.0);
            
    vec2 grad = vec2(
        n * a * cos(n * 3.14159265 * p.x / 2.0) * sin(m * 3.14159265 * p.y / 2.0),
        m * b * sin(m * 3.14159265 * p.x / 2.0) * cos(n * 3.14159265 * p.y / 2.0)
    );
    
    float d = abs(f) / max(length(grad), 0.0001);
    float line = smoothstep(uLineWidth + audioMod * 0.02, 0.0, d);
    
    vec3 col = vec3(0.1, 0.7, 1.0) * line * (1.0 + audioMod * 2.0);
    col += vec3(0.8, 0.2, 0.9) * line * 0.5;
    
    col = col / (1.0 + col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
