/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer4 / Main Visual] Luminous Voronoi stained-glass cells and faceted shading.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 random2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = shapeAudio(uAudioMid);
    
    vec2 i_st = floor(uv);
    vec2 f_st = fract(uv);
    
    float m_dist1 = 10.0;
    float m_dist2 = 10.0;
    vec2 m_point = vec2(0.0);
    
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 point = random2(i_st + neighbor);
            point = 0.5 + 0.5 * sin(t + 6.2831 * point);
            vec2 diff = neighbor + point - f_st;
            float dist = length(diff);
            
            if (dist < m_dist1) {
                m_dist2 = m_dist1;
                m_dist1 = dist;
                m_point = point;
            } else if (dist < m_dist2) {
                m_dist2 = dist;
            }
        }
    }
    
    float edge = m_dist2 - m_dist1;
    float border = smoothstep(0.0, 0.15 + mid * 0.1, edge);
    
    vec3 col = vec3(0.0);
    vec3 cellColor = 0.5 + 0.5 * sin(m_point.xyx * 3.1415 + vec3(0.0, 2.0, 4.0));
    
    col += cellColor * (1.0 - border) * (1.0 + mid);
    col += vec3(0.0, 0.8, 1.0) * (1.0 - smoothstep(0.0, 0.05, edge)) * uEdgeGlow;
    col += vec3(0.9, 0.1, 0.7) * m_dist1 * uFacetDepth * 0.5;
    
    gl_FragColor = vec4(col, 1.0);
}
