/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A brilliant stellar core emits sweeping symmetric radiation beams accompanied by concentric shockwave rings. [Layer3 / Blend: Add or Screen]",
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
      "DEFAULT": 1.0,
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * uSpeed * 0.1, 1.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float rings = pow(max(sin(r * uRingFreq - loopProg * 6.2831853), 0.0), 8.0);
    float beams = pow(abs(cos((theta - loopProg * 3.14159) * uBeamCount)), uBeamTightness);
    
    float bass = shapeAudio(uAudioLow);
    float core = 0.05 / (r + 0.01) * (1.0 + bass * 2.0);
    
    vec3 col = vec3(0.2, 0.7, 1.0) * rings + vec3(0.8, 0.9, 1.0) * beams + vec3(1.0) * core;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
