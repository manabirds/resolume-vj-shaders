/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Nested razor-sharp geometric diamond wireframe frames flank a clean pitch-black center logo safe zone with bright intersection flares. [Layer3 / Blend: Add or Screen]",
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
      "DEFAULT": 0.02,
      "MIN": 0.005,
      "MAX": 0.06
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "uAspectSkew",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uFlareGain",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uDirection",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": -1.0,
      "MAX": 1.0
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
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float rDist = abs(uv.x) + abs(uv.y) * uAspectSkew;
    
    float t = TIME * uSpeed * uDirection;
    float beat = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float centerMask = smoothstep(uCenterGap, uCenterGap + 0.15, rDist);
    
    float diamond = abs(uv.x) + abs(uv.y) * uAspectSkew;
    float wave = sin((diamond * uScale - t) * 6.2831853);
    
    float d = abs(wave) / max(fwidth(wave), 1e-4);
    float lineMask = smoothstep(uGlow, 0.0, d);
    
    float flare = pow(clamp(1.0 - abs(uv.x) * 2.0, 0.0, 1.0), 4.0) * pow(clamp(1.0 - abs(uv.y) * 2.0, 0.0, 1.0), 4.0);
    
    vec3 col = vec3(1.0, 1.0, 1.0) * lineMask * (1.0 + beat * 2.0);
    col += vec3(0.0, 0.8, 1.0) * lineMask * 0.5;
    col += vec3(0.9, 0.1, 0.8) * flare * uFlareGain;
    
    col *= centerMask;
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
