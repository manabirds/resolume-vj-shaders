/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Luminous stained-glass Voronoi cells fill the frame with faceted surface shading and ultra-bright glowing neon border networks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 st = uv * uScale;
    
    vec2 n = floor(st);
    vec2 f = fract(st);
    float d1 = 8.0, d2 = 8.0;
    vec2 nearestCenter = vec2(0.0);
    vec2 cellId = vec2(0.0);
    
    vec2 jitter = vec2(cos(t), sin(t)) * 0.2;
    
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
            o = 0.5 + 0.4 * sin(t + 6.2831853 * o + jitter);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < d1) {
                d2 = d1;
                d1 = d;
                nearestCenter = r;
                cellId = n + g;
            } else if(d < d2) {
                d2 = d;
            }
        }
    }
    
    d1 = sqrt(d1);
    d2 = sqrt(d2);
    float edge = d2 - d1;
    
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float glow = smoothstep(0.0, 0.12 * uEdgeGlow * (1.0 + audioPulse), edge);
    glow = 1.0 - glow;
    
    vec3 cellColor = 0.5 + 0.5 * cos(cellId.xyx * 0.5 + vec3(0.0, 2.0, 4.0));
    float facet = dot(nearestCenter, vec2(0.707)) * uFacetDepth;
    cellColor *= (0.7 + 0.3 * facet + 0.4 * audioPulse);
    
    vec3 neonColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.0, 0.8), fract(cellId.x * 0.1 + cellId.y * 0.15));
    vec3 col = mix(cellColor * 0.3, neonColor * 2.5, glow);
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
