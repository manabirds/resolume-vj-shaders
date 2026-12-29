/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Orthogonal and diagonal procedural circuit traces glow with traveling digital electrical packets across a balanced high-tech layout.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 3.0,
      "MAX": 16.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uTraceDensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uPacketRate",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 4.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 0.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
#define PI 3.14159265359

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = abs(uv) * uScale;
    
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float h = hash21(id);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    float d = 10.0;
    if (h > 0.5) {
        d = min(abs(f.x), abs(f.y));
    } else {
        d = abs(abs(f.x + f.y) * 0.707 - 0.35);
    }
    
    float edge = fwidth(d);
    float trace = smoothstep(0.08 + edge, 0.02, d);
    
    float packet = step(0.85, sin(h * 10.0 + t * uPacketRate + uAudioLow * 2.0));
    
    vec3 col = vec3(0.0, 0.6, 1.0) * trace * uGlow;
    col += vec3(1.0, 0.2, 0.8) * trace * packet * (1.0 + uAudioMid);
    
    float centerMask = smoothstep(uCenterDim, uCenterDim + 0.3, length(uv));
    col *= centerMask;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
