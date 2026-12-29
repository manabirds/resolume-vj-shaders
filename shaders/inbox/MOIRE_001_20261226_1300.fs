/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hypnotic interference patterns ripple across the screen as a rotating parallel line grid sweeps over concentric circular waves.",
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
  float audioBoost = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);

  float r = length(uv);
  float wave1 = sin(r * uDensity - t * 4.0);
  
  float ang = t * 0.5;
  mat2 rot = mat2(cos(ang), sin(ang), -sin(ang), cos(ang));
  vec2 p = rot * uv;
  float wave2 = sin(p.x * uDensity + uOffset * 10.0);

  float moire = abs(wave1 * wave2);
  moire = pow(moire, uSharpness * 0.2);

  vec3 col = vec3(0.0, 0.9, 1.0) * moire * (1.0 + audioBoost * 1.5);
  col = (1.0 - exp(-col * 1.3));
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;

  gl_FragColor = vec4(col, alpha);
}
