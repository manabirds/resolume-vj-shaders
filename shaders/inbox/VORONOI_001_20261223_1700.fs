/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Immersive luminous Voronoi stained-glass cells and faceted shading", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 random2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

    vec2 st = uv * (uScale + audioMod * 2.0);
    vec2 i_st = floor(st);
    vec2 f_st = fract(st);

    float m_dist1 = 10.0;
    float m_dist2 = 10.0;
    vec2 m_point = vec2(0.0);
    vec2 nearestId = vec2(0.0);

    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 point = random2(i_st + neighbor);
            point = 0.5 + 0.5 * sin(t + 6.2831853 * point);
            vec2 diff = neighbor + point - f_st;
            float dist = length(diff);
            if (dist < m_dist1) {
                m_dist2 = m_dist1;
                m_dist1 = dist;
                m_point = diff;
                nearestId = i_st + neighbor;
            } else if (dist < m_dist2) {
                m_dist2 = dist;
            }
        }
    }

    float edge = m_dist2 - m_dist1;
    float glow = uEdgeGlow / (edge + 0.05);
    
    vec3 cellColor = 0.5 + 0.5 * sin(nearestId.xyx + vec3(0.0, 2.0, 4.0));
    float facet = dot(m_point, vec2(0.707)) * uFacetDepth;
    
    vec3 col = cellColor * (0.4 + facet * 0.6);
    col += vec3(0.0, 0.9, 1.0) * glow * 0.15;
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
