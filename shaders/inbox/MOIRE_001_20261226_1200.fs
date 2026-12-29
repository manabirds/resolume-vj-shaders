/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A high-contrast Moire interference pattern superimposes polar concentric circular waves over a rotating parallel laser line grating to create hypnotic beat frequencies.",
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
  float r = length(uv);
  float loopProgress = mod(TIME * uSpeed * 0.3, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float audioBoost = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
  float wave1 = sin(r * uDensity - t);
  
  float c = cos(t * 0.5), s = sin(t * 0.5);
  mat2 rot = mat2(c, -s, s, c);
  vec2 rotUV = rot * uv;
  float wave2 = sin(rotUV.x * uDensity * 0.8 + uOffset * 10.0);
  
  float moire = abs(wave1 * wave2);
  moire = pow(moire, 2.0) * uSharpness * (1.0 + audioBoost);
  
  vec3 col = vec3(0.0, 0.9, 1.0) * moire;
  col = (1.0 - exp(-col * 1.3));
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = 1.0;
  if (uAlphaMode) {
    col *= smoothstep(0.02, 0.08, lum);
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
