/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec2 g = uv * uScale;
    vec2 n = floor(g);
    vec2 f = fract(g);
    
    float f1 = 8.0;
    float f2 = 8.0;
    vec2 bestCenter = vec2(0.0);
    vec2 bestCell = vec2(0.0);
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 cell = vec2(float(i), float(j));
            vec2 h = hash2(n + cell);
            vec2 jitter = 0.5 + 0.45 * vec2(cos(t + h.x * 6.2831853), sin(t + h.y * 6.2831853));
            vec2 diff = cell + jitter - f;
            float d = length(diff);
            if (d < f1) {
                f2 = f1;
                f1 = d;
                bestCenter = diff;
                bestCell = n + cell;
            } else if (d < f2) {
                f2 = d;
            }
        }
    }
    
    float edge = max(0.0, f2 - f1);
    float edgeGlow = (0.015 / (edge + 0.012)) * uEdgeGlow;
    vec3 edgeCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.7), sin(edge * 12.0 + t) * 0.5 + 0.5);
    
    vec2 ch = hash2(bestCell);
    vec3 cellCol = mix(vec3(0.05, 0.15, 0.55), vec3(0.55, 0.08, 0.65), ch.x);
    cellCol = mix(cellCol, vec3(0.1, 0.5, 0.8), ch.y * 0.5);
    
    float facet = clamp(dot(normalize(bestCenter + 0.001), vec2(0.707, 0.707)), -1.0, 1.0);
    float shading = 1.0 + facet * 0.4 * uFacetDepth - f1 * 0.5;
    cellCol *= max(0.1, shading);
    
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    cellCol += vec3(0.2, 0.6, 1.0) * audioPulse * (1.0 - f1);
    
    vec3 finalCol = cellCol + edgeCol * edgeGlow;
    finalCol = (finalCol * (2.51 * finalCol + 0.03)) / (finalCol * (2.43 * finalCol + 0.59) + 0.14);
    
    gl_FragColor = vec4(finalCol, 1.0);
}
