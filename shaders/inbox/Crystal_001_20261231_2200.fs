/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Complex gemstone facets generate shimmering caustic light rays and brilliant dispersion color splits.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.1
    }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 n = floor(uv);
    vec2 f = fract(uv);
    
    float m = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = vec2(hash(n + g));
            vec2 r = g + o - f;
            m = min(m, dot(r, r));
        }
    }
    
    vec3 col = vec3(0.0);
    float caustic = pow(m, 0.5 + 0.2 * sin(t));
    
    vec3 gemTone = vec3(0.1, 0.8, 0.6);
    col += gemTone * caustic * (1.0 + uDispersion);
    col += vec3(0.9, 0.3, 1.0) * (1.0 - m);
    
    gl_FragColor = vec4(col, 1.0);
}
