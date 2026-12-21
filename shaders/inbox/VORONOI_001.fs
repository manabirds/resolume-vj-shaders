/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual Loop] Luminous Stained Glass Voronoi Cells with Faceted Shading",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float midPulse = shapeAudio(uAudioMid);
    
    vec2 p = uv * uScale;
    vec2 ip = floor(p);
    vec2 fp = fract(p);
    
    vec2 mg, mr;
    float md = 8.0;
    vec2 mId;
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 h = hash2(ip + g);
            vec2 jitter = vec2(cos(h.x * 6.2831853 + loopT), sin(h.y * 6.2831853 + loopT)) * 0.45;
            vec2 r = g + 0.5 + jitter - fp;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
                mId = ip + g;
            }
        }
    }
    
    float mEdge = 8.0;
    for (int j = -2; j <= 2; j++) {
        for (int i = -2; i <= 2; i++) {
            vec2 g = mg + vec2(float(i), float(j));
            vec2 h = hash2(ip + g);
            vec2 jitter = vec2(cos(h.x * 6.2831853 + loopT), sin(h.y * 6.2831853 + loopT)) * 0.45;
            vec2 r = g + 0.5 + jitter - fp;
            if (dot(mr - r, mr - r) > 0.0001) {
                mEdge = min(mEdge, dot(0.5 * (mr + r), normalize(r - mr)));
            }
        }
    }
    
    vec2 cellH = hash2(mId);
    vec3 cSapphire = vec3(0.05, 0.15, 0.55);
    vec3 cIndigo = vec3(0.2, 0.05, 0.4);
    vec3 cAmethyst = vec3(0.4, 0.05, 0.35);
    vec3 baseCell = mix(cSapphire, mix(cIndigo, cAmethyst, cellH.y), cellH.x);
    
    vec3 facetNormal = normalize(vec3(mr.x, mr.y, 0.4 * uFacetDepth));
    vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT), 0.8));
    float diff = max(dot(facetNormal, lightDir), 0.05);
    float spec = pow(max(dot(reflect(-lightDir, facetNormal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    
    vec3 cellColor = baseCell * (diff * 1.5 + 0.2) + vec3(0.3, 0.6, 1.0) * spec;
    cellColor *= (1.0 + midPulse * 0.8);
    
    float borderDist = mEdge;
    float borderGlow = (0.015 / (borderDist + 0.008)) * uEdgeGlow;
    vec3 borderColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), cellH.x);
    
    vec3 finalCol = cellColor + borderColor * borderGlow;
    gl_FragColor = vec4(finalCol, 1.0);
}
