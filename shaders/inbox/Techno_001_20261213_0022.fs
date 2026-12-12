/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "gateScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "laserColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float box(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, vec2(0.0))) + min(max(d.x, d.y), 0.0);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    uv *= gateScale;
    uv *= rot(sin(t * 0.5) * 0.2);
    
    vec2 grid = abs(fract(uv - 0.5) - 0.5) / fwidth(uv);
    float line = min(grid.x, grid.y);
    
    float d1 = box(uv, vec2(1.2, 0.8));
    float d2 = box(uv, vec2(0.8, 1.2));
    float gate = abs(min(d1, d2)) - 0.05;
    
    vec3 col = vec3(0.0);
    
    vec3 lCol = laserColor.rgb;
    lCol = hsv2rgb(mod(rgb2hsv(lCol) + vec3(hueShift, 0.0, 0.0), 1.0));
    
    float metal = smoothstep(0.1, 0.0, gate);
    col += metal * vec3(0.2, 0.25, 0.3);
    
    float neon = smoothstep(0.05, 0.0, abs(gate));
    col += neon * lCol * (1.0 + audioMed * 2.0) * glowIntensity;
    
    float gridLines = 1.0 - min(line, 1.0);
    col += gridLines * 0.15 * lCol;
    
    float scanline = abs(sin(uv.y * 20.0 + t * 4.0));
    col += pow(scanline, 10.0) * lCol * 0.4;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
