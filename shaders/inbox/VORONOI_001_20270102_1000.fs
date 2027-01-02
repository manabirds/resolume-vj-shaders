/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Luminous stained-glass Voronoi cells stretch across a spherical catadioptric dome, revealing faceted internal tilt shading framed by blazing neon-lit interstitial seams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    
    vec2 n = floor(p);
    vec2 f = fract(p);
    float f1 = 8.0, f2 = 8.0;
    vec2 nearestCenter = vec2(0.0);
    vec2 nearestId = vec2(0.0);
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 cellId = n + g;
            vec2 jitter = 0.5 + 0.4 * vec2(cos(t + dot(cellId, vec2(1.2, 3.4))), sin(t + dot(cellId, vec2(2.3, 1.1))));
            vec2 r = g + jitter - f;
            float d = dot(r, r);
            if (d < f1) {
                f2 = f1;
                f1 = d;
                nearestCenter = r;
                nearestId = cellId;
            } else if (d < f2) {
                f2 = d;
            }
        }
    }
    
    f1 = sqrt(f1);
    f2 = sqrt(f2);
    float border = f2 - f1;
    float edge = smoothstep(0.0, 0.08 * uEdgeGlow, border);
    
    float hash = fract(sin(dot(nearestId, vec2(12.9898, 78.233))) * 43758.5453);
    vec3 cellColor = 0.5 + 0.5 * cos(6.2831853 * (hash + vec3(0.0, 0.33, 0.67)));
    
    float midVal = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float facet = dot(nearestCenter, vec2(0.707, 0.707)) * uFacetDepth + midVal * 0.4;
    vec3 col = cellColor * (0.4 + 0.6 * facet);
    
    vec3 neon = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), hash);
    col = mix(neon * (1.5 + uEdgeGlow), col, edge);
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
