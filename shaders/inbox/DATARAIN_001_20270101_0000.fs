/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural digital data rain streams downward in discrete vertical pixel columns without font textures, maintaining a wide dark center channel.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uColumns",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 16.0,
      "MAX": 96.0
    },
    {
      "NAME": "uTailLength",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.1,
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
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec2 grid = vec2(floor(uv.x * uColumns) / uColumns, uv.y);
  float h = hash12(vec2(grid.x, 12.34));
  
  if (h > uDensity) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float speedOffset = 1.0 + h * 3.0;
  float headPos = fract(-t * speedOffset * 0.2 + h * 10.0) * 2.0 - 1.0;
  float dist = grid.y - headPos;
  
  vec3 col = vec3(0.0);
  if (dist < 0.0 && dist > -uTailLength) {
    float intensity = smoothstep(-uTailLength, 0.0, dist);
    col = mix(vec3(0.0, 0.4, 0.8), vec3(0.8, 1.0, 1.0), intensity) * (1.0 + audioH * 2.0);
  }
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
