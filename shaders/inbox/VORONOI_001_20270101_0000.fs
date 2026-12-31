/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Luminous Voronoi stained-glass cells with faceted 3D shading glow with vibrant neon borders against a dark midnight backdrop.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tVec = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    vec2 n = floor(p);
    vec2 f = fract(p);
    
    float d1 = 8.0, d2 = 8.0;
    vec2 nearestCenter = vec2(0.0);
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.5 * sin(tVec + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < d1) {
                d2 = d1;
                d1 = d;
                nearestCenter = r;
            } else if (d < d2) {
                d2 = d;
            }
        }
    }
    
    float edge = sqrt(d2) - sqrt(d1);
    float edgeGlow = uEdgeGlow / max(edge, 1e-4);
    
    float audioShp = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 cellCol = vec3(0.1, 0.2, 0.5) + vec3(0.3, 0.1, 0.4) * dot(nearestCenter, vec2(0.7));
    vec3 col = cellCol * (1.0 + uFacetDepth * sqrt(d1)) + vec3(0.0, 0.9, 1.0) * edgeGlow * 0.05;
    
    col *= (1.0 + 1.0 * audioShp);
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
