/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Procedural vertical data columns stream glowing pixel segments downward without relying on external fonts. [Layer3 / Blend: Add or Screen]",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * uSpeed * 0.1, 1.0);
    
    float colIndex = floor((uv.x + 0.5) * uColumns);
    float hash = fract(sin(colIndex * 12.9898) * 43758.5453);
    
    float fallSpeed = 0.5 + hash * 2.0;
    float yOffset = fract(loopProg * fallSpeed + hash);
    
    float cellY = fract((uv.y - yOffset) * 10.0);
    float active = step(1.0 - uDensity, fract(sin(colIndex + floor((uv.y - yOffset) * 10.0)) * 43758.5453));
    
    float trail = smoothstep(0.0, uTailLength, 1.0 - fract((uv.y - yOffset)));
    float flash = shapeAudio(uAudioHigh) * 2.0;
    
    vec3 col = vec3(0.0, 1.0, 0.8) * active * trail * (1.0 + flash);
    col += vec3(1.0) * active * step(0.9, cellY) * trail;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
