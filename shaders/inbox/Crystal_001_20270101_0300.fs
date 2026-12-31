/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Dazzling prismatic crystal facets compute RGB chromatic dispersion, sharp caustic light rays, and glittering specular highlights across geometric cell boundaries.",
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
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.08,
      "MIN": 0.0,
      "MAX": 0.2
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioMed",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = pow(clamp(audioMed + uAudioMed, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    vec2 n = floor(p);
    vec2 f = fract(p);
    
    float m = 10.0;
    for(int y=-1; y<=1; y++) {
        for(int x=-1; x<=1; x++) {
            vec2 g = vec2(float(x), float(y));
            vec2 o = 0.5 + 0.4 * sin(t + 6.2831853 * fract(sin(n + g) * 43758.5453));
            m = min(m, length(g + o - f));
        }
    }
    
    float edge = smoothstep(0.0, 0.15 + audioMod * 0.1, m);
    vec3 col = vec3(0.0);
    col.r += (1.0 - edge) * (1.0 + uDispersion);
    col.g += (1.0 - edge);
    col.b += (1.0 - edge) * (1.0 - uDispersion);
    
    col *= vec3(0.2, 0.8, 1.0) * uGlow;
    col += vec3(0.9, 0.4, 1.0) * pow(1.0 - m, 4.0);
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
