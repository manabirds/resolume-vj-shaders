/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Luminous Stained-Glass Voronoi with Faceted Shading [Layer 4 Main Loop]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

vec3 palette(float t) {
    return 0.5 + 0.5 * cos(6.2831853 * (vec3(0.65, 0.5, 0.8) * t + vec3(0.0, 0.33, 0.67) + hueShift));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 gv = uv * uScale;
    vec2 cellId = floor(gv);
    vec2 cellF = fract(gv);
    
    float f1 = 8.0;
    float f2 = 8.0;
    vec2 nearestP = vec2(0.0);
    vec2 nearestId = vec2(0.0);
    
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 curId = cellId + neighbor;
            vec2 h = hash2(curId);
            vec2 jitter = 0.5 + 0.45 * vec2(cos(t + h.x * 6.28318), sin(t + h.y * 6.28318));
            vec2 diff = neighbor + jitter - cellF;
            float dist = length(diff);
            if (dist < f1) {
                f2 = f1;
                f1 = dist;
                nearestP = diff;
                nearestId = curId;
            } else if (dist < f2) {
                f2 = dist;
            }
        }
    }
    
    float edgeDist = f2 - f1;
    float edge = 0.012 / max(edgeDist, 0.001) * uEdgeGlow;
    vec3 edgeCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), clamp(sin(f1 * 12.0 + t) * 0.5 + 0.5, 0.0, 1.0));
    
    float hVal = fract(sin(dot(nearestId, vec2(12.9898, 78.233))) * 43758.5453);
    vec3 cellBase = palette(hVal);
    
    vec2 normFacet = normalize(nearestP + 0.0001);
    float facet = dot(normFacet, vec2(0.7071, 0.7071)) * 0.5 + 0.5;
    facet = pow(facet, 1.5) * uFacetDepth;
    
    float audioPulse = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 0.6;
    vec3 interior = cellBase * (0.35 + 0.65 * facet) * (1.0 - smoothstep(0.0, 1.2, f1)) * (1.0 + audioPulse);
    vec3 col = interior + edgeCol * edge;
    col = (1.0 - exp(-col * 1.3));
    
    gl_FragColor = vec4(col, 1.0);
}
