/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic pendulum orbs suspended from top pivots",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uOrbCount",
      "TYPE": "float",
      "DEFAULT": 14.0,
      "MIN": 6.0,
      "MAX": 20.0
    },
    {
      "NAME": "uDetune",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.6
    },
    {
      "NAME": "uOrbSize",
      "TYPE": "float",
      "DEFAULT": 0.022,
      "MIN": 0.008,
      "MAX": 0.05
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  float orbs = 0.0;
  for (int i = 0; i < 20; i++) {
    if (float(i) >= uOrbCount) continue;
    float fi = float(i);
    float freq = 1.0 + fi * uDetune;
    float angle = 0.8 * sin(loopT * 6.2831853 * freq);
    
    vec2 pivot = vec2(0.0, 0.5);
    float len = 0.7;
    vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * len;
    
    float d = length(uv - orbPos);
    orbs += smoothstep(uOrbSize, 0.0, d);
  }
  
  vec3 col = vec3(0.2, 1.0, 0.9) * orbs * (1.0 + 2.0 * audioBoost);
  col = (1.0 - exp(-col * 1.3));
  
  float luma = max(col.r, max(col.g, col.b));
  col = mix(col, vec3(0.0), smoothstep(0.02, 0.08, luma) == 0.0 ? 1.0 : 0.0);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
