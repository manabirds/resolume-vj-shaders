/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Luminous Voronoi stained-glass cells and faceted lighting fill the full frame for Layer 4 with glowing neon cell borders.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    vec2 n = floor(p), f = fract(p);
    float d1 = 8.0, d2 = 8.0;
    vec2 cellId = vec2(0.0);
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = 0.5 + 0.45 * sin(t + 6.2831853 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < d1) {
                d2 = d1; d1 = d;
                cellId = n + g;
            } else if(d < d2) {
                d2 = d;
            }
        }
    }
    d1 = sqrt(d1);
    d2 = sqrt(d2);
    float edge = d2 - d1;
    float midPulse = shapeAudio(uAudioMid);
    vec3 cellColor = 0.5 + 0.5 * cos(cellId.xyx * 0.5 + vec3(0.0, 2.0, 4.0));
    float facet = (d2 - d1) * uFacetDepth;
    vec3 col = cellColor * (0.4 + facet * 0.6) * (1.0 + midPulse);
    float neonEdge = smoothstep(0.0, 0.08 * uEdgeGlow, edge);
    col = mix(vec3(0.0, 0.9, 1.0), col, neonEdge);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
