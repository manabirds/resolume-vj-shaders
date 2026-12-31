/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Sharp multi-sided polygonal cells fracture white light into vibrant chromatic dispersion spectra with crisp caustic highlights.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 } ] }*/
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
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 st = uv * uScale;
    vec2 v = voronoi(st, t);
    
    float edge = length(v);
    float caustic = pow(clamp(1.0 - edge, 0.0, 1.0), 3.0);
    
    vec3 col = vec3(0.0);
    col.r += sin(edge * 10.0 - t + 0.0) * 0.5 + 0.5;
    col.g += sin(edge * 10.0 - t + 2.09) * 0.5 + 0.5;
    col.b += sin(edge * 10.0 - t + 4.18) * 0.5 + 0.5;
    
    col *= caustic * uGlow * (1.0 + audioVolume);
    
    gl_FragColor = vec4(col, 1.0);
}
