/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Thick volumetric neon gates recede into a high-energy festival stage corridor flanked by blazing light trails and rhythmic laser pulses.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv / max(abs(uv.x), abs(uv.y));
  float r = length(uv);
  
  float z = fract(1.0 / max(r, 0.05) - t * 2.0);
  float gate = smoothstep(0.4, 0.45, abs(p.x)) * smoothstep(0.4, 0.45, abs(p.y));
  
  vec3 col = palette(z + uHueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col *= gate * (1.0 / (r * r + 0.1)) * (1.0 + audioBoost * 2.5);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
