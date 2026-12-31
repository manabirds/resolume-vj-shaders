/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Polar concentric circular waves superimpose onto a rotating parallel line grid to generate intense high-contrast moiré interference bands.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 28.0,
      "MIN": 5.0,
      "MAX": 80.0
    },
    {
      "NAME": "uOffset",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uAudioFFT",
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
    float t = TIME * uSpeed;
    float beat = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float ang = atan(uv.y, uv.x);
    
    float cWave = sin(r * uDensity - t * 3.0);
    
    float rot = t * 0.2;
    float s = sin(rot), c = cos(rot);
    vec2 rotUv = mat2(c, -s, s, c) * uv;
    float gWave = sin((rotUv.x + uOffset) * uDensity * 0.8);
    
    float moire = cWave * gWave + beat * 0.5;
    float pattern = exp(-abs(moire) * uSharpness);
    
    vec3 col = vec3(0.0, 0.85, 1.0) * pattern;
    col += vec3(0.9, 0.2, 0.8) * pattern * 0.5;
    
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
