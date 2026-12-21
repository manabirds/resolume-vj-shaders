/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Luminous Voronoi stained-glass cells and faceted shading.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 hash22(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 st = uv * uScale;
    vec2 ip = floor(st);
    vec2 fp = fract(st);
    
    float mdist1 = 8.0;
    float mdist2 = 8.0;
    vec2 mpoint = vec2(0.0);
    
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 p = hash22(ip + neighbor);
            p = 0.5 + 0.5 * sin(t + 6.28318 * p);
            vec2 diff = neighbor + p - fp;
            float dist = length(diff);
            if (dist < mdist1) {
                mdist2 = mdist1;
                mdist1 = dist;
                mpoint = diff;
            } else if (dist < mdist2) {
                mdist2 = dist;
            }
        }
    }
    
    float edge = mdist2 - mdist1;
    float border = smoothstep(0.0, 0.1 * uEdgeGlow, edge);
    
    float audio = shapeAudio(uAudioMid);
    vec3 cellColor = mix(vec3(0.1, 0.3, 0.8), vec3(0.8, 0.1, 0.6), mdist1);
    vec3 col = cellColor * (0.5 + mdist1 * uFacetDepth);
    col = mix(vec3(0.0, 0.9, 1.0) * (1.0 + audio * 2.0), col, border);
    
    gl_FragColor = vec4(col, 1.0);
}
