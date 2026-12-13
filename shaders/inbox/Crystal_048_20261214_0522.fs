/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "facetDepth", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 } ] }*/
vec2 hash22(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return -1.0 + 2.0 * fract(sin(p) * 43758.5453123);
}

vec3 rgbShiftColor(float h) {
    vec3 c = h + vec3(0.0, 0.33, 0.67);
    return clamp(abs(fract(c) * 6.0 - 3.0) - 1.0, 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t)) * 0.2;
    
    vec2 p = uv * scale + tCircle;
    
    // Analytical 2D Voronoi / Crystal Facets
    vec2 n = floor(p);
    vec2 f = fract(p);
    
    vec2 mg, mr;
    float md = 8.0;
    for(int j=-1; j<=1; j++) {
        for(int i=-1; i<=1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            o = 0.5 + 0.5 * sin(t * 0.5 + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    
    float cellId = dot(n + mg, vec2(1.0, 57.0));
    float facetHeight = sin(cellId * 12.9898 + t) * 0.5 + 0.5;
    
    // Chromatic Dispersion (Refract Split)
    vec3 col = vec3(0.0);
    for(int i=0; i<3; i++) {
        float dOffset = float(i) * dispersion;
        vec2 sampleUv = uv + mr * (facetDepth * 0.1 + dOffset);
        float pattern = sin(length(sampleUv) * 12.0 - t * 2.0 + cellId);
        vec3 baseCol = rgbShiftColor(fract(facetHeight * 0.4 + float(i)*0.15 + hueShift));
        col[i] = smoothstep(0.0, 1.0, pattern) * (0.5 + 0.5 * facetHeight) * baseCol[i];
    }
    
    // Specular highlight & Caustics
    float spec = pow(max(0.0, 1.0 - sqrt(md)), 4.0);
    spec *= (1.0 + 0.5 * audioBass);
    col += vec3(1.0, 0.95, 0.9) * spec * 1.5;
    
    // Vignette and contrast
    col *= smoothstep(0.8, 0.2, length(uv));
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
