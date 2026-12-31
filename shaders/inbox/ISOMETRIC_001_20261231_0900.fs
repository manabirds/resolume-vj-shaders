/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sparse clusters of hollow skeletal prisms arranged along a tilted dimetric lattice heave upward in diagonal shear waves separated by wide black structural trenches.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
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
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uCellDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.5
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
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 0.9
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale * uCellDensity;
  p.xy += vec2(t * 0.5 * uDirection, t * 0.3);
  
  vec2 id = floor(p);
  vec2 f = fract(p);
  
  float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
  
  vec3 col = vec3(0.0);
  if (hash > uFillDropout) {
    float edge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
    float lineW = smoothstep(0.08, 0.02, edge);
    
    float wave = sin(id.x * 0.5 + id.y * 0.5 + t);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float waveMask = smoothstep(1.0 - uWaveWidth, 1.0, abs(wave));
    
    vec3 baseCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.3, 0.2, 1.0), hash);
    col = baseCol * lineW * (0.5 + 1.5 * waveMask + 2.0 * audioBoost) * uGlow;
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
