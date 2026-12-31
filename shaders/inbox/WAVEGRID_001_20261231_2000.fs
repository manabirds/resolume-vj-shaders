/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A 45-degree isometric acoustic wave mesh undulates across the lower viewport with glowing wireframe elevation lines and dark upper voids. [Layer3 / Blend: Add or Screen]",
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
    float t = TIME * uSpeed;
    float beat = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);
    vec2 p = rot45 * uv;
    
    float wave = sin(p.x * uScale + t) * cos(p.y * uScale - t) * (uAmplitude + beat * 0.1);
    float gridDist = abs(fract(p.x * uScale * 0.5 + t * 0.5) - 0.5) + abs(fract(p.y * uScale * 0.5 - t * 0.5) - 0.5);
    
    float lineMask = smoothstep(uNodeSize, 0.0, abs(wave - uv.y * 0.2));
    lineMask += smoothstep(0.05, 0.0, gridDist) * 0.3;
    
    vec3 col = vec3(0.0, 0.9, 1.0) * lineMask * (1.0 + beat * 1.5);
    col += vec3(1.0, 1.0, 1.0) * smoothstep(0.01, 0.0, abs(wave - uv.y * 0.2)) * 0.8;
    
    col *= smoothstep(-0.2, 0.2, uv.y + 0.3);
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
