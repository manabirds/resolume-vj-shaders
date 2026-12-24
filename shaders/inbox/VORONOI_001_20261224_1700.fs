/*{ "ISFVSN": "2.0", "DESCRIPTION": "Luminous Voronoi stained-glass cells and faceted shading for Layer 4", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 random2(vec2 p, float t) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return -1.0 + 2.0 * fract(sin(p) * 43758.5453123 + t * 0.2);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    uv *= uScale;
    vec2 i_st = floor(uv);
    vec2 f_st = fract(uv);
    
    float m_dist1 = 10.0;
    float m_dist2 = 10.0;
    vec2 m_point;
    
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 point = random2(i_st + neighbor, t);
            vec2 diff = neighbor + point - f_st;
            float dist = length(diff);
            if (dist < m_dist1) {
                m_dist2 = m_dist1;
                m_dist1 = dist;
                m_point = diff;
            } else if (dist < m_dist2) {
                m_dist2 = dist;
            }
        }
    }
    
    float edge = m_dist2 - m_dist1;
    float glow = smoothstep(0.0, 0.15 * uEdgeGlow, edge);
    
    float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 cellColor = vec3(
        sin(i_st.x * 1.5 + i_st.y * 2.3) * 0.5 + 0.5,
        cos(i_st.x * 2.1 - i_st.y * 1.2) * 0.5 + 0.5,
        sin(i_st.x * 0.8 + t) * 0.5 + 0.5
    );
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), cellColor, 0.6);
    col *= (1.0 - glow) * (1.0 + audioMid);
    col += vec3(1.0, 0.2, 0.8) * (1.0 - glow);
    
    gl_FragColor = vec4(col, 1.0);
}
