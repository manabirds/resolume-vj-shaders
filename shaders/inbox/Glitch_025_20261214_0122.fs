/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Glitch"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "sliceDensity",
      "TYPE": "float",
      "DEFAULT": 15.0,
      "MIN": 2.0,
      "MAX": 50.0
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float audioFactor = 1.0 + audioBass * 0.5;
    
    float sliceY = floor(uv.y * sliceDensity);
    float sliceOffset = step(0.8, noise(vec2(sliceY, floor(t * 2.0)))) * (noise(vec2(sliceY, t)) - 0.5) * 0.2 * glitchIntensity * audioFactor;
    
    vec2 uvR = uv + vec2(0.015 * glitchIntensity + sliceOffset, 0.0);
    vec2 uvG = uv + vec2(sliceOffset, 0.0);
    vec2 uvB = uv + vec2(-0.015 * glitchIntensity + sliceOffset, 0.0);
    
    float streamR = step(0.9, fract(uvR.x * 10.0 + t * 3.0 + noise(vec2(sliceY, 1.0))));
    float streamG = step(0.9, fract(uvG.x * 10.0 + t * 3.0 + noise(vec2(sliceY, 2.0))));
    float streamB = step(0.9, fract(uvB.x * 10.0 + t * 3.0 + noise(vec2(sliceY, 3.0))));
    
    vec3 col = vec3(0.0);
    col.r += streamR * primaryColor.r;
    col.g += streamG * primaryColor.g;
    col.b += streamB * primaryColor.b;
    
    float scanline = sin(uv.y * RENDERSIZE.y * 1.5) * 0.15;
    col -= scanline;
    
    vec3 baseCol = hsv2rgb(vec3(hueShift + p.x * 0.2 + t * 0.05, 0.8, 0.9));
    col += baseCol * (0.2 + 0.3 * abs(sin(p.y * 5.0 - t)));
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
