/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails flying outward from central safe zone for Layer 3.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uTrailLength",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.1,
      "MAX": 1.2
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.15,
      "MIN": 0.02,
      "MAX": 0.5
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioBoost = shapeAudio(uAudioLow);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  if (r > uSpread) {
    float id = floor(theta * 10.0 * uDensity);
    float offset = fract(sin(id * 78.233) * 43758.5453);
    float speedFactor = 1.0 + offset * 2.0;
    float pos = fract(t * speedFactor * 0.2 + offset);
    
    float trail = smoothstep(uTrailLength, 0.0, abs(r - (pos * 1.5)));
    col += vec3(0.2, 0.7, 1.0) * trail * (1.0 + audioBoost * 2.0);
  }

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
