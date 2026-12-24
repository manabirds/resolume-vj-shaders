/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with multi-phase afterglow trails.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uFreqA",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uFreqB",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.025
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
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float minDist = 10.0;
    const int MAX_SEG = 48;
    for (int i = 0; i < MAX_SEG; i++) {
        float pt = float(i) / float(MAX_SEG) * 6.28318 + t;
        float px = sin(uFreqA * pt + 0.5) * 0.45;
        float py = sin(uFreqB * pt) * 0.45;
        vec2 p = vec2(px, py);
        float dist = length(uv - p);
        minDist = min(minDist, dist);
    }
    
    float intensity = uGlow / (minDist * minDist + 0.0001);
    intensity *= (1.0 + audioM * 2.5);
    
    col = vec3(0.0, 0.9, 1.0) * intensity * 0.15;
    col += vec3(0.2, 1.0, 0.6) * intensity * 0.1;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
