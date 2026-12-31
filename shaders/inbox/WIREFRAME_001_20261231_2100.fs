/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A retro-futuristic perspective wireframe landscape extends toward a glowing horizon line with electric mountain peaks.",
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
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float horizonY = 0.0;
    vec3 col = vec3(0.0);
    
    if (uv.y < horizonY) {
        float perspective = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * perspective, perspective * 0.5 - t);
        
        vec2 grid = abs(fract(p * uGridDensity) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        float gridMask = 1.0 - min(line, 1.0);
        
        vec3 synthCol = mix(vec3(1.0, 0.1, 0.7), vec3(0.0, 0.8, 1.0), abs(uv.x));
        col += synthCol * gridMask * perspective * 0.15;
    } else {
        float glow = exp(-uv.y * 5.0) * uHorizonGlow * (1.0 + audio);
        col += vec3(1.0, 0.3, 0.8) * glow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
