/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.005, "MAX": 0.2 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.6, 1.0, 1.0] } ] }*/
vec3 hash3(vec3 p) {
    p = fract(p * vec3(443.897, 441.423, 437.195));
    p += dot(p, p.yxz + 19.19);
    return fract(vec3((p.x + p.y) * p.z, (p.x + p.z) * p.y, (p.y + p.z) * p.x));
}

float voronoi2d(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    float m = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash3(vec3(n + g, 0.0)).xy;
            o = 0.5 + 0.5 * sin(t + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < m) {
                m = d;
            }
        }
    }
    return sqrt(m);
}

vec3 spectrum(float n) {
    vec3 c = cos(n * 6.28318 + vec3(0.0, 2.094, 4.188));
    return c * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t)) * 0.2;
    
    vec2 p = uv * facetScale + tCircle;
    float v1 = voronoi2d(p, t);
    float v2 = voronoi2d(p * 1.5 - tCircle, -t);
    
    float n = v2 - v1;
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 3; i++) {
        float offset = float(i) * dispersion;
        float sampleV = voronoi2d(p + vec2(offset), t);
        float caustic = pow(clamp(1.0 - abs(sampleV - 0.3), 0.0, 1.0), 6.0);
        vec3 colSlice = spectrum(float(i) * 0.2 + hueShift + sampleV);
        col[i] = caustic * (colSlice[i] + 0.2);
    }
    
    float spec = pow(clamp(1.0 - v1, 0.0, 1.0), 12.0);
    col += vec3(spec * 1.2) * primaryColor.rgb;
    
    col += vec3(audioBass * 0.3, audioMed * 0.2, audioHigh * 0.4);
    col *= glow;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
