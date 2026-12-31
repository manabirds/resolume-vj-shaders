/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Luminous Voronoi stained-glass cells fill the full frame with faceted 3D shading and razor-sharp glowing neon border frames.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    vec2 n = floor(p);
    vec2 f = fract(p);
    
    float d1 = 8.0;
    vec2 nearestPoint = vec2(0.0);
    vec2 cellId = vec2(0.0);
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = 0.5 + 0.45 * sin(t + 6.2831853 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < d1) {
                d1 = d;
                nearestPoint = r;
                cellId = n + g;
            }
        }
    }
    d1 = sqrt(d1);
    
    float edge = 1.0 - smoothstep(0.02, 0.08 + audioMod * 0.05, d1);
    vec3 cellColor = 0.5 + 0.5 * cos(cellId.xyx * 0.5 + vec3(0.0, 2.0, 4.0));
    
    vec3 col = cellColor * (0.3 + 0.7 * (1.0 - d1 * uFacetDepth));
    col += vec3(0.0, 0.8, 1.0) * edge * uEdgeGlow;
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
