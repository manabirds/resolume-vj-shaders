/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "facetScale",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 15.0
    },
    {
      "NAME": "dispersion",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.005,
      "MAX": 0.1
    },
    {
      "NAME": "specularGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "gemColor",
      "TYPE": "color",
      "DEFAULT": [0.8, 0.2, 0.9, 1.0]
    }
  ]
}*/
vec2 hash22(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(vec2(p.x * p.y, (p.x + p.y) * p.x));
}

vec3 voronoi(vec2 x) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            o = 0.5 + 0.5 * sin(TIME * 0.2 + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return vec3(md, mr);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec2 p = uv * facetScale;
    float rot = t * 0.2;
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    p = m * p;

    vec3 c = voronoi(p);
    float facet = c.x;

    float edge = smoothstep(0.0, 0.08, facet);
    float caustic = pow(1.0 - facet, 3.0) * specularGlow;
    float audioPulse = 1.0 + audioMed * 0.8;

    vec3 col = vec3(0.0);
    col.r += sin(facet * 10.0 + hueShift * 6.28 + dispersion) * caustic;
    col.g += sin(facet * 10.0 + hueShift * 6.28) * caustic;
    col.b += sin(facet * 10.0 + hueShift * 6.28 - dispersion) * caustic;
    
    col *= gemColor.rgb * audioPulse * edge;
    col += vec3(smoothstep(0.7, 1.0, caustic)) * 0.8;

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
