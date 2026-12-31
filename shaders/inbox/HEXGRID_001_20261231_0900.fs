/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Crisp hexagonal outlines stretch across a wide dark field while concentric energy waves travel smoothly outward across cell borders, briefly igniting interlocking edge facets before fading to pure black. [Layer3 / Blend: Add or Screen]",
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
  ],
  "CREDIT": "Expert VJ Programmer",
  "TYPE": "FF_SOURCE"
}*/
precision mediump float;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec2 hexCoord(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    return dot(a, a) < dot(b, b) ? a : b;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec2 p = uv * uScale;
    vec2 h = hexCoord(p);
    float hexDist = max(dot(abs(h), normalize(vec2(1.0, 1.73205))), abs(h.x));
    
    float d = abs(hexDist - 0.45);
    float pulse = sin(length(uv) * 10.0 - t * 3.0 + uWaveMode * 6.2831) * 0.5 + 0.5;
    pulse += 0.5 * shapeAudio(uAudioMid);
    
    vec3 col = vec3(0.0);
    float edge = smoothstep(uEdgeWidth, uEdgeWidth * 0.2, d);
    
    vec3 gridColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), pulse);
    col = gridColor * edge * (0.8 + 0.5 * pulse);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
