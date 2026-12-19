/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D Standing Wave Resonance Filaments",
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
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float n = uModeN + sin(t) * 0.5;
    float m = uModeM + cos(t) * 0.5;
    
    float x = uv.x;
    float y = uv.y;
    
    float a = 1.0;
    float b = 1.0;
    float f = a * sin(n * 3.14159265 * x) * sin(m * 3.14159265 * y) +
              b * sin(m * 3.14159265 * x) * sin(n * 3.14159265 * y);
              
    // Approximate gradient magnitude for uniform thickness
    float gx = a * n * 3.14159265 * cos(n * 3.14159265 * x) * sin(m * 3.14159265 * y) +
               b * m * 3.14159265 * cos(m * 3.14159265 * x) * sin(n * 3.14159265 * y);
    float gy = a * m * 3.14159265 * sin(n * 3.14159265 * x) * cos(m * 3.14159265 * y) +
               b * n * 3.14159265 * sin(m * 3.14159265 * x) * cos(n * 3.14159265 * y);
    float gradLen = max(length(vec2(gx, gy)), 0.0001);
    
    float dist = abs(f) / gradLen;
    float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    
    float filament = smoothstep(uLineWidth + audioMod * 0.02, 0.0, dist);
    float glow = 0.005 / (dist + 0.002);
    
    vec3 tint = mix(vec3(0.0, 1.0, 0.8), vec3(0.8, 0.2, 1.0), 0.5 + 0.5 * sin(t + length(uv)));
    vec3 col = tint * filament + vec3(0.2, 0.6, 1.0) * glow * 0.5;
    
    col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
