/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black hole eclipse accretion disk and corona flare.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.28,
      "MIN": 0.1,
      "MAX": 0.5
    },
    {
      "NAME": "uSwirl",
      "TYPE": "float",
      "DEFAULT": 1.8,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uCorona",
      "TYPE": "float",
      "DEFAULT": 7.5,
      "MIN": 2.0,
      "MAX": 20.0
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
#ifdef GL_ES
precision highp float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioL = pow(clamp(audioLow, 0.0, 1.0), 2.5) * uAudioLow;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x) + uSwirl / max(r, 0.05) - t;
    
    vec3 col = vec3(0.0);
    if (r > uRadius) {
        float coronaGlow = exp(-abs(r - uRadius) * uCorona) * (1.0 + audioL * 3.0);
        float disk = sin(a * 6.0) * 0.5 + 0.5;
        col = vec3(1.0, 0.6, 0.1) * coronaGlow + vec3(1.0, 0.9, 0.5) * disk * coronaGlow;
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
