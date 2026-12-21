/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Retro Perspective Wireframe Landscape Effect",
  "CATEGORIES": [
    "WIREFRAME",
    "Overlay"
  ],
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
  ],
  "CREDIT": "Expert VJ Shader"
}*/
#define TWO_PI 6.28318530718

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float horizonY = -0.1;
    vec3 col = vec3(0.0);
    
    if (uv.y < horizonY) {
        float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
        float invY = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * invY, invY);
        p.y -= t * 2.0;
        
        float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
        float edgeMask = abs(uv.x);
        float mountain = (sin(p.x * 2.0) * cos(p.y * 0.5) + sin(p.x * 5.0) * 0.3) * uMountainHeight * (1.0 + edgeMask * 1.5);
        
        vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        float gridFactor = 1.0 - min(line, 1.0);
        
        float depthFade = clamp(invY * 0.1, 0.0, 1.0);
        vec3 lineColor = mix(vec3(0.0, 0.6, 1.0), vec3(0.8, 0.2, 1.0), edgeMask * 0.5);
        
        col += lineColor * gridFactor * depthFade * (1.0 + audioBoost * 2.0);
        
        if (invY > 8.0 + mountain * 5.0) {
            col += vec3(0.2, 0.9, 1.0) * gridFactor * 0.5;
        }
    }
    
    float horizonDist = abs(uv.y - horizonY);
    float glow = uHorizonGlow * exp(-horizonDist * 15.0);
    col += vec3(0.0, 0.8, 1.0) * glow * (1.0 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
