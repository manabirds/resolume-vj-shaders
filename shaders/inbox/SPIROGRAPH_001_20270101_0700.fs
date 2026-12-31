/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested epitrochoid and hypotrochoid spirograph curves form a translucent sacred geometry halo with iridescent thin-film glow and a clear center.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.75
    },
    {
      "NAME": "uHarmonicRatio",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 3.0,
      "MAX": 11.0
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  vec3 col = vec3(0.0);
  if (r > uCenterGap) {
    float curve = sin(theta * uHarmonicRatio + t) * 0.15 + 0.55;
    float d = abs(r - curve * uScale);
    
    float glow = 0.012 / (d + 0.003) * uGlow;
    vec3 iridescence = 0.5 + 0.5 * cos(6.2831853 * (r * 3.0 + vec3(0.0, 0.33, 0.67) + t * 0.2));
    
    col += iridescence * glow * (1.0 + uAudioGain * 0.5);
  }
  
  col = col / (1.0 + col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
