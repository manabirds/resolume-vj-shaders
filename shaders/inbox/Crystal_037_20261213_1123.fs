/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetGrid", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "refractionSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "shimmer", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return vec3(sqrt(md), mr);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 gridUV = uv * facetGrid;
    vec3 v = voronoi(gridUV, t);
    
    // Facet normal derivation
    vec3 norm = normalize(vec3(v.yz, 0.4));
    vec3 light = normalize(vec3(cos(t), sin(t), 0.7));
    
    vec3 col = vec3(0.0);
    
    // Chromatic dispersion
    for (int i = 0; i < 3; i++) {
        float shift = float(i - 1) * refractionSplit * (1.0 + audioHigh * 0.5);
        vec3 vDisp = voronoi(gridUV + norm.xy * shift, t);
        float facetEdge = smoothstep(0.02, 0.08, vDisp.x);
        float diff = clamp(dot(norm, light), 0.0, 1.0);
        float spec = pow(clamp(dot(reflect(-light, norm), vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 24.0) * shimmer;
        col[i] = (facetEdge * diff * gemColor[i] + spec);
    }
    
    // Diamond sparkling facets
    float spark = pow(max(0.0, 1.0 - v.x * 2.5), 6.0) * (1.2 + 0.6 * audioBass);
    col += vec3(spark) * 0.7;
    
    gl_FragColor = vec4(col, 1.0);
}
