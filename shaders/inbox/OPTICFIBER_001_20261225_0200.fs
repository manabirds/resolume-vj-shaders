/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial glowing optical fiber strands with logo protection center safe zone.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "uFiberCount",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 32.0,
      "MAX": 64.0
    },
    {
      "NAME": "uTipCurl",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 6.0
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Safe zone check
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    // Fiber angular pattern
    float id = floor(a * uFiberCount / 6.2831853);
    float fa = fract(a * uFiberCount / 6.2831853) - 0.5;
    
    // Tip curl and bend
    float strand = smoothstep(0.4, 0.0, abs(fa) + uTipCurl * sin(r * 5.0 - t));
    
    // Traveling pulses
    float pulsePos = fract(r * uScale - t * uPulseRate + id * 0.1);
    float pulse = smoothstep(0.1, 0.0, abs(pulsePos - 0.5));
    float audioBoost = 1.0 + shapeAudio(uAudioLow) * 3.0;
    
    float intensity = strand * (0.2 + pulse * 2.5 * audioBoost) * uGlow;
    intensity *= smoothstep(uCenterGap, uCenterGap + 0.1, r);
    
    // Pinpoint sparkle tips in cyan, emerald, white
    vec3 col = vec3(0.0, 0.8, 1.0) * intensity;
    col += vec3(0.1, 1.0, 0.7) * strand * pulse * 1.5;
    col += vec3(1.0) * step(0.95, pulse) * intensity;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
