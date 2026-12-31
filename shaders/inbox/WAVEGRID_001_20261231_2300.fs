/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A 45-degree isometric wireframe mesh undulates with complex acoustic wave interference nodes.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 20.0
    },
    {
      "NAME": "uAmplitude",
      "TYPE": "float",
      "DEFAULT": 0.14,
      "MIN": 0.02,
      "MAX": 0.35
    },
    {
      "NAME": "uNodeSize",
      "TYPE": "float",
      "DEFAULT": 0.025,
      "MIN": 0.005,
      "MAX": 0.06
    },
    {
      "NAME": "uAudioMid",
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
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(audioMid, 0.0, 1.0), 2.5);
    
    // Rotate 45 degrees
    float c = 0.70710678, s = 0.70710678;
    mat2 rot45 = mat2(c, -s, s, c);
    vec2 p = rot45 * uv * uScale;
    
    float waveSum = 0.0;
    const int MAX_WAVES = 12;
    for (int i = 0; i < MAX_WAVES; i++) {
        float fi = float(i) * 0.52359878;
        vec2 dir = vec2(cos(fi), sin(fi));
        float ph = dot(p, dir) + t * (1.0 + 0.2 * float(i));
        waveSum += sin(ph) * (uAmplitude + 0.15 * audioMod);
    }
    
    float gridDist = length(fract(p - 0.5) - 0.5);
    float nodes = smoothstep(uNodeSize, 0.0, gridDist);
    
    float luma = abs(waveSum) * 0.35 + nodes * 0.8;
    luma = smoothstep(0.02, 0.08, luma);
    
    vec3 col = vec3(0.05, 0.7, 1.0) * luma + vec3(0.9, 0.95, 1.0) * nodes * audioMod;
    col = col / (1.0 + col);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
