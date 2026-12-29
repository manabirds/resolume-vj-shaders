/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Layer 4 / Luminous Voronoi stained-glass cells with faceted shading and neon borders.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0},
    {"NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5},
    {"NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
vec2 hash2( vec2 p ) {
    p = vec2( dot(p,vec2(127.1,311.7)), dot(p,vec2(269.5,183.3)) );
    return -1.0 + 2.0*fract(sin(p)*43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    
    vec2 n = floor(uv);
    vec2 f = fract(uv);
    
    float m_dist = 10.0;
    vec2 m_point;
    
    for (int j=-1; j<=1; j++) {
        for (int i=-1; i<=1; i++) {
            vec2 g = vec2(float(i),float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.5 * sin(t + 6.28318 * o);
            vec2 r = g + o - f;
            float d = dot(r,r);
            if (d < m_dist) {
                m_dist = d;
                m_point = r;
            }
        }
    }
    
    float f1 = sqrt(m_dist);
    float border = smoothstep(0.0, 0.1 * uEdgeGlow, f1);
    
    vec3 cellCol = vec3(0.1, 0.4, 0.8) + vec3(0.5, 0.1, 0.4) * sin(m_point.x * 3.14);
    vec3 col = mix(vec3(0.0, 0.9, 1.0) * uEdgeGlow, cellCol * (0.5 + 0.5 * uFacetDepth), border);
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
