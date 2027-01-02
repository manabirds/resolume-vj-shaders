/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Ultra-thin laser strands radiate outward from a protected central black circle, terminating in brilliant micro-spark nodes.",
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
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.002,
      "MAX": 0.03
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uFiberCount",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 24.0,
      "MAX": 64.0
    },
    {
      "NAME": "uTipCurl",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float angleId = floor(a * uFiberCount / 3.14159265 * 0.5);
  float fiberAngle = (angleId + 0.5) * (6.2831853 / uFiberCount);
  float angleDiff = abs(a - fiberAngle);
  
  float mask = step(uCenterGap, r) * smoothstep(uGlow * 2.0, 0.0, angleDiff * r);
  float pulse = sin(r * 15.0 - t * uPulseRate + angleId);
  float spark = step(0.9, fract(r * 5.0 - t)) * smoothstep(0.7, uCenterGap, r);
  
  vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(0.0, 1.0, 0.8), pulse * 0.5 + 0.5);
  col += vec3(1.0, 1.0, 1.0) * spark * (1.5 + audio * 2.0);
  col *= mask * uScale;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
