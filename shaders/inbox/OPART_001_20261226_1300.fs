/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast radial interference lines warp through a dynamic spherical lens deformation to generate a mesmerizing depth illusion.",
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
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uBulge",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uArcFreq",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.7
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
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 col = vec3(0.0);
    if (r > uCenterDim) {
        float bulgeR = r / (1.0 + uBulge * exp(-r * r * 5.0) * (1.0 + 0.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5)));
        float pattern = sin(bulgeR * uArcFreq - t * 2.0);
        float edge = fwidth(pattern);
        float line = smoothstep(0.0, 0.15 + edge, abs(pattern));
        
        col = vec3(0.9, 0.9, 1.0) * (1.0 - line) + vec3(0.0, 0.7, 1.0) * line;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
