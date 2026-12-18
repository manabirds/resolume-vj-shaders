/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Prismatic Crystal Facets",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sharpness", "TYPE": "float", "DEFAULT": 15.0, "MIN": 2.0, "MAX": 40.0 }
  ]
}*/
vec2 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = 0.5 + 0.5 * sin(t + 6.2831 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return mr;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    vec2 r = voronoi(p, tCircle.x * 2.0);
    float facetLine = exp(-length(r) * sharpness);
    
    vec3 lightDir = normalize(vec3(tCircle, 1.0));
    vec3 normal = normalize(vec3(r, 0.5));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 3; i++) {
        float shift = float(i - 1) * dispersion;
        vec2 dispersionUV = p + normal.xy * shift;
        vec2 rDisp = voronoi(dispersionUV, tCircle.x * 2.0);
        float caustic = exp(-abs(length(rDisp) - 0.2) * 10.0);
        col[i] = diff * 0.5 + caustic * 0.8 + spec;
    }
    
    vec3 gemTone = 0.5 + 0.5 * cos(hueShift * 6.283 + vec3(0.0, 2.0, 4.0) + length(uv) * 3.0);
    col = mix(col, col * gemTone, 0.7) + facetLine * glowIntensity * gemTone;
    col *= smoothstep(0.8, 0.1, length(uv));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
