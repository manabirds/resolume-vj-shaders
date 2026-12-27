/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A rotating polar radar arm sweeps steadily across concentric range rings in dark space, awakening bright target blips that fade along smooth phosphor decay arcs.",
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
  ]
}*/
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float rotTime = loopProgress * TWO_PI;
    
    vec3 col = vec3(0.0);
    
    // Concentric range rings
    float ringDist = abs(fract(r * uRings - 0.5) - 0.5) / fwidth(r * uRings);
    float ringMask = smoothstep(1.2, 0.0, ringDist);
    col += vec3(0.0, 0.5, 0.7) * ringMask * 0.4;
    
    // Crosshair SDFs
    float crosshair = min(abs(uv.x), abs(uv.y));
    float crossMask = smoothstep(0.003, 0.0, crosshair) * step(r, 0.45);
    col += vec3(0.0, 0.8, 0.9) * crossMask * 0.6;
    
    // Rotating sweep beam with exponential phosphor wake
    float angleDiff = mod(theta - rotTime, TWO_PI);
    float sweep = exp(-uSweepFade * angleDiff) * step(r, 0.48);
    col += vec3(0.0, 1.0, 0.9) * sweep;
    
    // Target blips
    float audioHighBoost = shapeAudio(uAudioHigh);
    for (int i = 0; i < 8; i++) {
        if (float(i) >= uBlipCount) continue;
        float seed = float(i) + 1.3;
        float blipTheta = mod(seed * 2.4, TWO_PI);
        float blipR = 0.15 + 0.25 * fract(sin(seed * 43.1) * 43758.5453);
        vec2 blipPos = vec2(blipR * cos(blipTheta), blipR * sin(blipTheta));
        float dBlip = length(uv - blipPos);
        
        float passTime = mod(blipTheta - rotTime + TWO_PI, TWO_PI);
        float flash = exp(-passTime * 5.0) * (1.0 + 2.0 * audioHighBoost);
        float blipShape = smoothstep(0.02, 0.005, dBlip);
        col += vec3(1.0, 1.0, 1.0) * blipShape * max(flash, 0.1);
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
