/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric shockwave rings expand outward from a high-intensity stellar core while symmetric rotating laser beams sweep the surrounding void.",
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float ringWave = sin(r * uRingFreq - t * 4.0);
  float rings = pow(max(ringWave, 0.0), 8.0) * smoothstep(0.8, 0.1, r);
  
  float beamRot = theta - tCircle.x * 0.5;
  float beams = pow(abs(cos(beamRot * uBeamCount)), uBeamTightness) * smoothstep(0.7, 0.05, r);
  
  float core = 0.03 / (r + 0.01) * (1.0 + audioBoost * 3.0);
  
  vec3 col = vec3(0.0);
  col += vec3(0.1, 0.6, 1.0) * rings * (1.0 + audioBoost * 2.0);
  col += vec3(0.5, 0.9, 1.0) * beams;
  col += vec3(0.8, 0.95, 1.0) * core;
  
  col = acesApprox(col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
