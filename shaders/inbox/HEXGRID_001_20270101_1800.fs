/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Glowing hexagonal lattice cells pulse with outward cascading light waves across wide pitch-black margins. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 hexCoord(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    return length(a) < length(b) ? a : b;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    vec2 h = hexCoord(p);
    float d = max(dot(abs(h), normalize(vec2(1.0, 1.73205))), abs(h.x));
    float distFromCenter = length(uv);
    float wave = sin(distFromCenter * 12.0 - t * 4.0 + uWaveMode * 6.283) * 0.5 + 0.5;
    float audioBoost = shapeAudio(uAudioMid) * 0.8;
    float edge = smoothstep(uEdgeWidth, uEdgeWidth + 0.02, d);
    float pattern = (1.0 - edge) * (wave + audioBoost);
    vec3 col = vec3(0.0, 0.7, 1.0) * pattern * 1.5;
    col += vec3(0.9, 0.1, 0.6) * pattern * wave * 0.6;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
