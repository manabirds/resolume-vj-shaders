/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An architectural field of hollow floating isometric wireframe cubes ripples with sparse diagonal wave distortion.",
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
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uCellDensity",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 15.0
    },
    {
      "NAME": "uWaveWidth",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uFillDropout",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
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
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Isometric projection mapping
    vec2 isoCoord = vec2(uv.x * 0.866 - uv.y * 0.5, uv.x * 0.866 + uv.y * 0.5) * uCellDensity;
    vec2 id = floor(isoCoord);
    vec2 f = fract(isoCoord) - 0.5;
    
    float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    if (hash < uFillDropout) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float wave = sin(dot(id, vec2(0.7, 0.7)) * uWaveWidth + t * uDirection + audioMod * 3.0);
    float boxEdge = max(abs(f.x), abs(f.y));
    float wireframe = smoothstep(0.42, 0.48, boxEdge) * (0.5 + 0.5 * wave);
    
    vec3 col = vec3(0.0, 0.7, 1.0) * wireframe * uGlow;
    col += vec3(0.8, 0.2, 1.0) * smoothstep(0.48, 0.5, boxEdge) * 0.5;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
