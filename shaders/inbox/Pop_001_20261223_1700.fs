/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Bright, cute Pop festival VJ visual with glossy 3D candy shapes and bokeh bubbles.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.4,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioMed",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float sdHeart(vec2 p) {
    p.y -= 0.2;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35;
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                    dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * (p.x + p.y > 0.5 ? 1.0 : -1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioM = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioMed;
    
    vec2 p = uv * uScale;
    p.y += sin(t + p.x * 2.0) * 0.2;
    
    float d = sdHeart(p);
    float heart = smoothstep(0.05, 0.0, d - audioM * 0.1);
    
    vec3 col = mix(vec3(1.0, 0.2, 0.6), vec3(0.2, 0.9, 1.0), uv.y + 0.5);
    col += vec3(1.0, 0.9, 0.2) * heart * 1.5;
    col *= uGlow;
    
    gl_FragColor = vec4(col, 1.0);
}
