/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Isometric wireframe cube lattice with diagonal wave",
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
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uCellDensity",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "uWaveWidth",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uFillDropout",
      "TYPE": "float",
      "DEFAULT": 0.3,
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  
  vec2 grid = uv * uCellDensity;
  vec2 id = floor(grid);
  vec2 f = fract(grid) - 0.5;
  
  float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
  if (hash < uFillDropout) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float d = min(abs(f.x), abs(f.y));
  float wire = smoothstep(0.06, 0.02, d);
  
  float wave = sin((uv.x + uv.y) * 2.0 - loopT * 6.2831853);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float luma = wire * max(0.0, wave) * uGlow * (1.0 + 2.0 * audioBoost);
  vec3 col = vec3(0.2, 0.9, 1.0) * luma;
  
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
