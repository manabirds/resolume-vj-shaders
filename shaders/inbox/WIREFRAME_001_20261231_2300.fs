/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A retro-futuristic wireframe mountain range rolls toward a glowing grid horizon under a dark sky.",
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
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float horizonY = -0.1;
    vec3 col = vec3(0.0);
    
    if (uv.y < horizonY) {
        float z = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * z, z - t * 2.0);
        p.y += audioMod * 0.5;
        
        float mtn = (sin(p.x * 0.5) * cos(p.y * 0.25) + sin(p.x * 1.5)) * uMountainHeight;
        float grid = abs(fract(p.x * uGridDensity) - 0.5) + abs(fract(p.y * 0.1 * uGridDensity) - 0.5);
        
        float lineIntensity = smoothstep(0.15, 0.0, grid);
        col = vec3(0.0, 0.8, 1.0) * lineIntensity * (z * 0.08);
    } else {
        float glow = uHorizonGlow / (abs(uv.y - horizonY) + 0.1);
        col = vec3(0.2, 0.5, 1.0) * glow * 0.15;
    }
    
    col = col / (1.0 + col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
