/*{ "ISFVSN": "2.0", "DESCRIPTION": "Extruded stained-glass Voronoi facets pack edge to edge beneath luminous lead-cane seam borders, shimmering with shifting directional shading as migrating cell sites flip crystalline edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    vec2 n = floor(p);
    vec2 f = fract(p);
    
    float d1 = 8.0, d2 = 8.0;
    vec2 nearestPoint = vec2(0.0);
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
            o = 0.5 + 0.42 * sin(t + 6.28318 * o);
            float d = length(g + o - f);
            if (d < d1) {
                d2 = d1;
                d1 = d;
                nearestPoint = g + o;
            } else if (d < d2) {
                d2 = d;
            }
        }
    }
    
    float border = d2 - d1;
    float audioKick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 cellColor = mix(vec3(0.0, 0.4, 0.8), vec3(0.8, 0.1, 0.6), sin(nearestPoint.x * 3.14 + t) * 0.5 + 0.5);
    vec3 borderCol = vec3(0.0, 0.9, 1.0) * uEdgeGlow;
    
    float facet = clamp((d2 - d1) * uFacetDepth, 0.0, 1.0);
    vec3 col = mix(borderCol / (border + 0.05), cellColor * facet, smoothstep(0.02, 0.08, border));
    col *= (1.0 + audioKick);
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
