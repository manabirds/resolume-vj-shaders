/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Retro-futuristic perspective wireframe landscape.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGridDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.4,
      "MAX": 3.0
    },
    {
      "NAME": "uMountainHeight",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHorizonGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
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
precision highp float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioL = pow(clamp(audioLow, 0.0, 1.0), 2.5) * uAudioLow;
    
    vec3 col = vec3(0.0);
    float horizonY = 0.0;
    
    if (uv.y < horizonY) {
        float dz = horizonY - uv.y;
        vec2 p = vec2(uv.x / dz, 1.0 / dz - t);
        p *= uGridDensity;
        
        vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
        float line = min(grid.x, grid.y);
        float gridFactor = 1.0 - min(line, 1.0);
        
        float mtn = sin(p.x * 0.5) * cos(p.y * 0.2) * uMountainHeight;
        if (dz < 0.5 + mtn * 0.1) {
            col = vec3(0.0, 0.8, 1.0) * gridFactor * (1.5 + audioL * 2.0);
        }
    }
    
    float glow = uHorizonGlow / (abs(uv.y - horizonY) + 0.05);
    col += vec3(1.0, 0.2, 0.8) * glow * 0.1;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
