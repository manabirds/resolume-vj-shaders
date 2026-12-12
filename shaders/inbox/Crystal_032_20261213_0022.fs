/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "facetScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "dispersion",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.0,
      "MAX": 0.1
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gemColor",
      "TYPE": "color",
      "DEFAULT": [0.1, 0.6, 1.0, 1.0]
    }
  ]
}*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float voronoi(vec2 x) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    float md = 8.0;
    for(int j=-1; j<=1; j++) {
        for(int i=-1; i<=1; i++) {
            vec2 g = vec2(float(i),float(j));
            vec2 o = sin(time * 0.5 + 6.3 * fract(sin(vec2(dot(n+g,vec2(127.1,311.7)), dot(n+g,vec2(269.5,183.3))))*43758.5453));
            vec2 r = g + o - f;
            float d = dot(r,r);
            if(d < md) md = d;
        }
    }
    return sqrt(md);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    uv *= rot(t * 0.25);
    
    vec2 st = uv * facetScale;
    float v1 = voronoi(st + vec2(cos(t), sin(t)) * 0.2);
    float v2 = voronoi(st * 1.5 - vec2(sin(t), cos(t)) * 0.2);
    
    float facet = abs(v1 - v2);
    float caustic = pow(1.0 - abs(sin(v1 * 10.0 - t * 2.0)), 8.0);
    
    vec2 normal = vec2(dFdx(v1), dFdy(v1)) * 5.0;
    float ndotl = max(dot(normalize(vec3(normal, 1.0)), normalize(vec3(cos(t), sin(t), 1.0))), 0.0);
    
    vec3 col = vec3(0.0);
    float r = voronoi(st + normal * dispersion);
    float g = voronoi(st);
    float b = voronoi(st - normal * dispersion);
    
    vec3 baseCol = gemColor.rgb;
    baseCol = hsv2rgb(mod(rgb2hsv(baseCol) + vec3(hueShift + t * 0.05, 0.0, 0.0), 1.0));
    
    col.r += pow(1.0 - r, 3.0) * baseCol.r;
    col.g += pow(1.0 - g, 3.0) * baseCol.g;
    col.b += pow(1.0 - b, 3.0) * baseCol.b;
    
    col += caustic * 0.5 * vec3(0.8, 0.9, 1.0);
    col += pow(ndotl, 4.0) * glowIntensity * vec3(1.0);
    
    col += audioBass * 0.3 * vec3(0.5, 0.8, 1.0);
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
