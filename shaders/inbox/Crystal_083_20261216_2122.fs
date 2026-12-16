/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "refractionAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.6, 1.0, 1.0] } ] }*/
vec2 random2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453123);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    
    vec3 m = vec3(8.0);
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = random2(n + g);
            o = 0.5 + 0.5 * sin(t + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < m.x) {
                m.z = m.x;
                m.x = d;
                m.y = o.x;
            } else if (d < m.z) {
                m.z = d;
            }
        }
    }
    return vec3(sqrt(m.x), m.y, m.z - m.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float audioBoost = 1.0 + audioMed * 0.5;
    
    vec2 st = uv * facetDensity;
    vec3 c = voronoi(st, t);
    
    float facetEdge = c.z;
    float facetPattern = c.x;
    
    float rSplit = voronoi(st + vec2(0.02 * refractionAmount, 0.0), t).x;
    float bSplit = voronoi(st - vec2(0.02 * refractionAmount, 0.0), t).x;
    
    vec3 baseCol = primaryColor.rgb;
    vec3 crystalR = vec3(1.0, 0.2, 0.3) * smoothstep(0.4, 0.0, rSplit);
    vec3 crystalG = baseCol * smoothstep(0.4, 0.0, facetPattern);
    vec3 crystalB = vec3(0.1, 0.4, 1.0) * smoothstep(0.4, 0.0, bSplit);
    
    vec3 col = (crystalR + crystalG + crystalB) * audioBoost;
    
    float caustic = pow(1.0 - facetEdge, 4.0) * 2.0;
    col += vec3(0.8, 0.9, 1.0) * caustic;
    
    float baseHue = atan(baseCol.g, baseCol.r) + hueShift * 6.2831853;
    col = mix(col, col.gbr * hsv2rgb(vec3(baseHue, 0.8, 1.0)), hueShift);
    
    gl_FragColor = vec4(col, 1.0);
}
