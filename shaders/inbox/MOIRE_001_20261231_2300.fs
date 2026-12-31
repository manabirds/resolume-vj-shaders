/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast Moire interference patterns superimpose polar concentric circular waves onto a rotating parallel laser grid to create complex interference fringes.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 28.0,
      "MIN": 5.0,
      "MAX": 80.0
    },
    {
      "NAME": "uOffset",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uAudioFFT",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0},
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
  
  float r = length(uv);
  float audioBoost = pow(clamp(uAudioFFT + audioBass, 0.0, 1.0), 2.5);
  
  float wave1 = sin(r * uDensity - t * 4.0);
  
  float c = cos(t * 0.5), s = sin(t * 0.5);
  mat2 rot = mat2(c, -s, s, c);
  vec2 uvRot = rot * uv;
  float wave2 = sin((uvRot.x + uOffset) * uDensity);
  
  float moire = abs(wave1 * wave2);
  moire = pow(moire, uSharpness * 0.2) * (1.0 + audioBoost);
  
  vec3 neonGreen = vec3(0.1, 1.0, 0.4);
  vec3 neonCyan = vec3(0.0, 0.8, 1.0);
  vec3 col = mix(neonGreen, neonCyan, 0.5 + 0.5 * sin(t + r)) * moire;
  
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
