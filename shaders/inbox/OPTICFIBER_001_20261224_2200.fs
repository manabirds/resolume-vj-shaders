/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Radial Optical Fiber Strands and Sparks. [Layer3 / Blend: Add or Screen]",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["OPTICFIBER", "Source"],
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
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "uFiberCount",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 32.0,
      "MAX": 64.0
    },
    {
      "NAME": "uTipCurl",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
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
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float audio = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    float angleId = floor(theta * uFiberCount / 6.28318);
    float localTheta = fract(theta * uFiberCount / 6.28318) - 0.5;
    
    float curl = sin(r * 5.0 - t * uPulseRate + angleId) * uTipCurl * 0.1;
    float fiber = smoothstep(0.03, 0.0, abs(localTheta + curl));
    
    float pulse = sin(r * 15.0 - t * uPulseRate * 3.0 + angleId * 2.0);
    pulse = smoothstep(0.8, 1.0, pulse) * (1.0 + audio * 2.0);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * fiber * (0.5 + pulse * 1.5) * uGlow;
    col += vec3(0.0, 1.0, 0.6) * smoothstep(0.02, 0.0, abs(r - fract(t * 0.5))) * fiber;
    
    float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    col *= safeMask;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
