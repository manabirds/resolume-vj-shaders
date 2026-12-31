/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An Apollonian gasket fractal renders glowing tangent-circle rings that recursively nest into intricate neon configurations around a dark core.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uFoldOffset",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -0.5,
      "MAX": 0.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.004,
      "MAX": 0.04
    },
    {
      "NAME": "uAudioLow",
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
    float beat = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float s = 1.0;
    
    for (int i = 0; i < 6; i++) {
        p = abs(p - uFoldOffset) - 0.5;
        float r2 = dot(p, p);
        float k = max(r2, 0.0001);
        p /= k;
        s *= k;
    }
    
    float d = abs(length(p) - 1.0) / s;
    float lineMask = smoothstep(uGlow, 0.0, d);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * lineMask * (1.0 + beat * 2.0);
    col += vec3(1.0, 0.5, 0.9) * lineMask * 0.4;
    
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
