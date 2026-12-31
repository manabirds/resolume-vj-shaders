/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Luminous Voronoi stained-glass cells glow with faceted 3D shading.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 st = uv * uScale;
    vec2 n = floor(st);
    vec2 f = fract(st);
    
    float md = 8.0;
    float md2 = 8.0;
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.5 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md2 = md;
                md = d;
            } else if (d < md2) {
                md2 = d;
            }
        }
    }
    
    float c = sqrt(md2) - sqrt(md);
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = mix(vec3(0.1, 0.2, 0.6), vec3(0.8, 0.1, 0.9), md);
    col += vec3(0.0, 0.9, 1.0) * pow(max(0.0, 1.0 - c * uEdgeGlow), 2.0);
    col *= (1.0 + audioPulse * uFacetDepth);
    
    gl_FragColor = vec4(col, 1.0);
}
