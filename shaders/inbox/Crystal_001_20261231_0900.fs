/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sharp polygonal crystal shards split incoming virtual rays into distinct chromatic caustic streaks and glittering edge glints as shifting facet angles throw crisp spectral flashes across dark space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 8.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ],
  "CREDIT": "Expert VJ Programmer",
  "TYPE": "FF_SOURCE"
}*/
precision mediump float;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

float voronoiDist(vec2 p, float t) {
    vec2 n = floor(p), f = fract(p);
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = 0.5 + 0.45 * sin(t + 6.2831 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
            float d = length(g + o - f);
            md = min(md, d);
        }
    }
    return md;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.7853;
    
    vec2 p = uv * uScale;
    float vR = voronoiDist(p + vec2(uDispersion, 0.0), t);
    float vG = voronoiDist(p, t);
    float vB = voronoiDist(p - vec2(uDispersion, 0.0), t);
    
    float edgeR = smoothstep(0.02, 0.08, abs(vR));
    float edgeG = smoothstep(0.02, 0.08, abs(vG));
    float edgeB = smoothstep(0.02, 0.08, abs(vB));
    
    vec3 col = vec3(1.0 - edgeR, 1.0 - edgeG, 1.0 - edgeB);
    col = pow(col, vec2(4.0)) * uGlow;
    col += vec3(0.1, 0.4, 0.8) * (1.0 / (vG + 0.2)) * 0.15;
    col *= (1.0 + 0.5 * shapeAudio(uAudioHigh));
    
    col = col / (1.0 + col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
