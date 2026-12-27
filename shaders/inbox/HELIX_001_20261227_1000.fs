/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin glowing helical strands twist smoothly around an open central axis in dark space, linked by pseudo-3D luminous rungs pulsed by a traveling excitation wave.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.5
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 3.2,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uRungFreq",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 28.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.014,
      "MIN": 0.004,
      "MAX": 0.04
    },
    {
      "NAME": "uAudioMid",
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
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv;
    float angle = 0.5;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    p = rot * p;
    
    vec3 col = vec3(0.0);
    float audioBoost = shapeAudio(uAudioMid);
    
    float phase = p.x * uTwist + t;
    float y1 = sin(phase);
    float y2 = -y1;
    float d1 = abs(p.y - y1);
    float d2 = abs(p.y - y2);
    
    float depth1 = cos(phase);
    float depth2 = -depth1;
    
    float strand1 = smoothstep(uGlow, 0.0, d1) * (0.6 + 0.4 * depth1);
    float strand2 = smoothstep(uGlow, 0.0, d2) * (0.6 + 0.4 * depth2);
    
    col += vec3(0.0, 0.8, 1.0) * strand1 * (1.0 + audioBoost);
    col += vec3(0.0, 1.0, 0.6) * strand2 * (1.0 + audioBoost);
    
    // Rung bridges
    float rungGrid = fract(p.x * uRungFreq + t * 0.5);
    if (rungGrid < 0.15 && abs(p.y) < abs(y1)) {
        float rungLine = abs(p.y - mix(y1, y2, 0.5));
        float rungMask = smoothstep(0.01, 0.0, rungLine);
        col += vec3(1.0, 1.0, 1.0) * rungMask * 0.8;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
