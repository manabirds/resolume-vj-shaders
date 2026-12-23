/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric shockwave rings, symmetric rotating beams, and star core.",
  "CREDIT": "VJ Artist",
  "CATEGORIES": ["PULSAR"],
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float tLoop = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float ringPhase = r * uRingFreq - tLoop * 5.0;
  float rings = pow(max(sin(ringPhase), 0.0), 8.0);
  rings *= smoothstep(0.8, 0.1, r);
  
  float rot = -tLoop * 0.7;
  float beam = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness);
  beam *= smoothstep(0.7, 0.0, r);
  
  float core = 0.04 / (r + 0.01) * (0.5 + 0.5 * audioBoost);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.9, 1.0) * rings * (1.0 + audioBoost * 2.5);
  col += vec3(0.2, 0.6, 1.0) * beam * (1.0 + audioBoost);
  col += vec3(1.0, 1.0, 1.0) * core;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
