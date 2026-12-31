/*{
"ISFVSN": "2.0",
"TYPE": "SOURCE",
"DESCRIPTION": "[Layer4 / Main Visual] Luminous Voronoi stained-glass cells shimmer with faceted shading and neon-lit boundary frames.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0},
{"NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5},
{"NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
{"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    
    vec2 n = floor(uv);
    vec2 f = fract(uv);
    float d1 = 8.0;
    
    for(int j=-1; j<=1; j++) {
        for(int i=-1; i<=1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = 0.5 + 0.45 * sin(t + 6.28 * fract(sin(vec2(dot(n+g, vec2(127.1, 311.7)), dot(n+g, vec2(269.5, 183.3)))) * 43758.5453));
            float d = length(g + o - f);
            d1 = min(d1, d);
        }
    }
    
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float edge = smoothstep(0.0, 0.1, d1);
    
    vec3 col = vec3(0.1, 0.3, 0.8) * (1.0 - edge) * uEdgeGlow;
    col += vec3(0.8, 0.1, 0.9) * (d1 * uFacetDepth);
    col += vec3(0.0, 0.9, 0.8) * audioMod * 0.5;
    
    gl_FragColor = vec4(col, 1.0);
}
