/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Sharp faceted crystal geometry refracts light into prismatic diamond sparkles and dynamic caustic rays across an intricate geometric interior.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioHigh",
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
    float audioMod = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float d = 10.0;
    for(int y=-1; y<=1; y++) {
        for(int x=-1; x<=1; x++) {
            vec2 o = vec2(float(x), float(y));
            vec2 r = o + sin(ip + o) * 0.5;
            d = min(d, length(fp - r));
        }
    }
    
    float facet = smoothstep(0.0, 0.5, d) * uSparkle;
    float glint = pow(clamp(1.0 - d, 0.0, 1.0), 6.0) * (1.0 + audioMod * 3.0);
    
    vec3 col = vec3(0.0);
    col.r += facet * (0.5 + uDispersion);
    col.g += facet;
    col.b += facet * (1.5 - uDispersion);
    col += vec3(1.0, 0.95, 0.9) * glint;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
