/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A retro-futuristic wireframe mountain grid rushes steadily toward the viewer beneath a luminous horizon while keeping the upper sky open in pitch-black darkness.",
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
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    
    float horizonY = -0.1;
    if (uv.y < horizonY) {
        float denom = max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x, 1.0) / denom;
        float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
        p.y -= loopProgress * 10.0;
        
        float audioBoost = shapeAudio(uAudioLow);
        float mtn = (sin(p.x * 1.5) * cos(p.y * 0.5) + sin(p.x * 3.2)) * uMountainHeight * (1.0 + audioBoost);
        
        vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        float gridMask = smoothstep(1.2, 0.0, line);
        
        float depthFade = clamp(denom * 0.4, 0.0, 1.0);
        col += vec3(0.0, 0.8, 1.0) * gridMask * depthFade;
    } else {
        float glowDist = uv.y - horizonY;
        float glow = exp(-glowDist * 6.0) * uHorizonGlow;
        col += vec3(0.0, 0.5, 0.9) * glow;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
