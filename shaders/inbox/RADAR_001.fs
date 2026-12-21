/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar Radar Sweep and Blips Effect",
  "CATEGORIES": [
    "RADAR",
    "Overlay"
  ],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.5
    },
    {
      "NAME": "uRings",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uSweepFade",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uBlipCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 0.0,
      "MAX": 8.0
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
  ],
  "CREDIT": "Expert VJ Shader"
}*/
#define TWO_PI 6.28318530718

float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float r = length(uv) * 2.0;
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    vec3 col = vec3(0.0);
    
    float ringFrac = fract(r * uRings);
    float ringLine = smoothstep(0.02, 0.0, abs(ringFrac - 0.5) - 0.42);
    float ringMask = step(r, 1.0);
    col += vec3(0.0, 0.5, 0.8) * ringLine * ringMask * 0.4;
    
    float crossX = smoothstep(0.003, 0.0, abs(uv.x)) * step(abs(uv.y), 0.5);
    float crossY = smoothstep(0.003, 0.0, abs(uv.y)) * step(abs(uv.x), 0.5);
    col += vec3(0.0, 0.7, 1.0) * (crossX + crossY) * ringMask * 0.3;
    
    float sweepAngle = mod(theta - t, TWO_PI);
    if (sweepAngle > TWO_PI) sweepAngle -= TWO_PI;
    float sweep = exp(-uSweepFade * sweepAngle) * step(r, 1.0);
    col += vec3(0.2, 0.9, 1.0) * sweep;
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    const int MAX_BLIPS = 8;
    for(int i = 0; i < MAX_BLIPS; i++) {
        if (float(i) >= uBlipCount) continue;
        
        float seed = float(i) * 13.37;
        float blipTheta = hash(seed) * TWO_PI;
        float blipDist = 0.2 + 0.6 * hash(seed * 2.0);
        
        vec2 blipPos = vec2(blipDist * cos(blipTheta), blipDist * sin(blipTheta));
        float blipD = length(uv - blipPos);
        
        float angleDiff = mod(t - blipTheta, TWO_PI);
        float flash = smoothstep(0.3, 0.0, angleDiff);
        
        float blipShape = smoothstep(0.03, 0.005, blipD);
        col += vec3(1.0, 1.0, 1.0) * blipShape * (flash + audioBoost * 1.5);
        
        float blipRing = smoothstep(0.05, 0.04, blipD) - smoothstep(0.04, 0.03, blipD);
        col += vec3(0.0, 0.8, 1.0) * blipRing * flash * 0.8;
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
