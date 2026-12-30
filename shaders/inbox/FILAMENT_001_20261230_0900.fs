/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged branching plasma veins crackle violently between wide peripheral emitter zones, tracing flickering ridged-noise lightning paths that fade cleanly into deep obsidian silence.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 4
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 8
    },
    {
      "NAME": "tightness",
      "TYPE": "float",
      "DEFAULT": 10,
      "MIN": 3,
      "MAX": 24
    },
    {
      "NAME": "symmetry",
      "TYPE": "float",
      "DEFAULT": 4,
      "MIN": 1,
      "MAX": 8
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 p = uv * scale;
    float n = abs(noise(p + t) - 0.5) * 2.0;
    float plasma = pow(1.0 - n, tightness);
    
    plasma *= (1.0 + shapeAudio(audioHigh) * 2.0);
    
    vec3 col = vec3(0.3, 0.7, 1.0) * plasma;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
