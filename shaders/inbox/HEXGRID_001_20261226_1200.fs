/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A luminous glowing hexagonal grid pulses with propagating energy waves across a pitch-black background while maintaining a vast negative space for layer overlays.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 18.0
    },
    {
      "NAME": "uEdgeWidth",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.01,
      "MAX": 0.12
    },
    {
      "NAME": "uWaveMode",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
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
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

vec2 hexCoords(vec2 uv) {
  vec2 rGrid = vec2(1.0, 1.73205); 
  vec2 hGrid = rGrid * 0.5;
  vec2 a = mod(uv, rGrid) - hGrid;
  vec2 b = mod(uv - hGrid, rGrid) - hGrid;
  return length(a) < length(b) ? a : b;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * speed, 8.0);
  float mid = shapedFft(uAudioMid, TIME, 3.0);

  vec2 h = hexCoords(uv);
  float hexSdf = max(dot(abs(h), normalize(vec2(1.0, 1.73205))), abs(h.x));

  float wave = sin(length(uv) * 3.0 - t * 3.14159 + uWaveMode * 6.28) * 0.5 + 0.5;
  float border = smoothstep(uEdgeWidth, uEdgeWidth - 0.02, hexSdf);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * border * wave;
  col += vec3(0.9, 0.1, 0.8) * border * pow(mid, 2.5) * 0.8;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
