/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A luminous star core ejects symmetric rotating photon beams and concentric electromagnetic shockwaves into the surrounding void.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uRingFreq",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uBeamCount",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBeamTightness",
      "TYPE": "float",
      "DEFAULT": 40.0,
      "MIN": 10.0,
      "MAX": 120.0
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
#define PI 3.14159265359

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    float rings = sin(r * uRingFreq - t * 3.0);
    rings = pow(max(rings, 0.0), 8.0);
    
    float beamAngle = theta + t * 0.5;
    float beams = pow(abs(cos(beamAngle * uBeamCount)), uBeamTightness);
    
    float core = 0.05 / (r + 0.05);
    core *= (1.0 + 2.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    
    vec3 col = vec3(0.0, 0.7, 1.0) * rings * 1.5;
    col += vec3(0.8, 0.2, 1.0) * beams * (0.8 + 0.5 * sin(t));
    col += vec3(1.0) * core;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
