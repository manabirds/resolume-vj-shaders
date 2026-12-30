/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Multifaceted crystal geometry splits light into RGB chromatic dispersion rays and glittering caustic caustic reflections.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 } ] }*/
float voronoi(vec2 p, float t) {
    vec2 n = floor(p), f = fract(p);
    float d = 8.0;
    for(int j=-1; j<=1; j++) {
        for(int i=-1; i<=1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n+g, vec2(127.1,311.7)), dot(n+g, vec2(269.5,183.3)))) * 43758.5453);
            o = 0.5 + 0.5 * sin(t + 6.28 * o);
            d = min(d, length(g + o - f));
        }
    }
    return d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 p = uv * uScale;
    
    float vR = voronoi(p + vec2(0.02 * uDispersion, 0.0), t);
    float vG = voronoi(p, t);
    float vB = voronoi(p - vec2(0.02 * uDispersion, 0.0), t);
    
    vec3 col = vec3(0.0);
    col.r += pow(1.0 - vR, 3.0);
    col.g += pow(1.0 - vG, 3.0);
    col.b += pow(1.0 - vB, 3.0);
    
    col *= uGlow;
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
