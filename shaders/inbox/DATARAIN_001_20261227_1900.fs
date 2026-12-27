/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural digital data rain cascades down discrete vertical pixel columns without textures on a pure pitch-black background.",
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
float hash(float n) {
  return fract(sin(n) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec2 grid = vec2(uColumns, uColumns * (RENDERSIZE.y / RENDERSIZE.x));
  vec2 st = uv * grid + grid * 0.5;
  
  float colIndex = floor(st.x);
  float speedFactor = 1.0 + hash(colIndex) * 2.0;
  float dropY = fract(st.y / grid.y + t * speedFactor + hash(colIndex * 13.1));
  
  float head = smoothstep(uTailLength, 0.0, dropY);
  float tail = smoothstep(1.0, 0.0, dropY) * (1.0 - head);
  
  float sparsity = step(1.0 - uDensity, hash(colIndex * 7.3));
  
  vec3 col = vec3(0.0);
  col += vec3(0.9, 1.0, 0.9) * head * sparsity * (1.0 + high * 2.0);
  col += vec3(0.1, 0.8, 0.4) * tail * sparsity;
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
