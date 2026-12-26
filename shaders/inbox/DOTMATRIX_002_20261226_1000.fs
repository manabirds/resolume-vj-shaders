/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Anti-aliased circular LED diodes arranged across a crisp Cartesian matrix pulse in radius and brightness under interfering wave envelopes against wide pitch-black spacing. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGridScale",
      "TYPE": "float",
      "DEFAULT": 36.0,
      "MIN": 16.0,
      "MAX": 72.0
    },
    {
      "NAME": "uWaveFreq",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDotContrast",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioBoost = shapeAudio(uAudioLow) * 2.0;

  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellF = fract(gridUV) - 0.5;
  
  float distFromCenter = length(cellId / uGridScale);
  float wave = sin(distFromCenter * uWaveFreq * 10.0 - t * 3.0) * cos(cellId.x * 0.2 + t);
  float amp = 0.5 + 0.5 * wave + audioBoost;
  
  float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(cellF);
  float aa = fwidth(d);
  float dotShape = 1.0 - smoothstep(radius - aa, radius + aa, d);
  
  vec3 cyanColor = vec3(0.0, 0.8, 1.0);
  vec3 magentaColor = vec3(1.0, 0.1, 0.6);
  vec3 whiteFlash = vec3(1.0);
  
  vec3 col = mix(cyanColor, magentaColor, amp);
  if (amp > 0.8) {
    col = mix(col, whiteFlash, (amp - 0.8) * 5.0);
  }
  col *= dotShape;
  
  col = col / (col + vec3(1.0));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
