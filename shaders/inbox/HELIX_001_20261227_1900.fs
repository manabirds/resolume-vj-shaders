/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["HELIX"],
  "DESCRIPTION": "Two intertwined glowing double-helix strands connect through pulsing transverse bridge lights as they twist endlessly upward through deep space. [Layer3 / Blend: Add or Screen]",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  vec2 p = uv * vec2(2.5, 1.0);
  float y1 = sin(p.y * uTwist + t);
  float y2 = -y1;
  
  float d1 = abs(p.x - y1 * 0.4);
  float d2 = abs(p.x - y2 * 0.4);
  
  float rungs = abs(fract(p.y * uRungFreq * 0.1 + t * 0.5) - 0.5);
  float rungMask = smoothstep(0.05, 0.0, rungs) * step(abs(p.x), 0.4);

  float s1 = uGlow / (d1 + 0.01);
  float s2 = uGlow / (d2 + 0.01);
  float rungsGlow = rungMask * (0.5 + audioMid) * 0.8;

  vec3 col = vec3(0.0, 0.8, 1.0) * s1 + vec3(0.2, 1.0, 0.6) * s2 + vec3(1.0, 0.3, 0.8) * rungsGlow;
  
  float edgeFade = smoothstep(1.15, 0.75, abs(uv.x));
  col *= edgeFade;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
