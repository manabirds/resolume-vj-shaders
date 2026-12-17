/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 st = uv * uScale;
    vec2 i_st = floor(st);
    vec2 f_st = fract(st);
    
    float m_dist1 = 8.0;
    float m_dist2 = 8.0;
    vec2 min_point;
    vec2 min_cell;
    
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 point = hash22(i_st + neighbor);
            point = 0.5 + 0.4 * vec2(cos(t + point.x * 6.28318), sin(t + point.y * 6.28318));
            vec2 diff = neighbor + point - f_st;
            float dist = length(diff);
            if (dist < m_dist1) {
                m_dist2 = m_dist1;
                m_dist1 = dist;
                min_point = diff;
                min_cell = i_st + neighbor;
            } else if (dist < m_dist2) {
                m_dist2 = dist;
            }
        }
    }
    
    float border = m_dist2 - m_dist1;
    float glow = uEdgeGlow / (border * 20.0 + 0.01);
    float audio = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    
    vec2 cellHash = hash22(min_cell);
    vec3 cellColor = 0.5 + 0.5 * cos(cellHash.x * 6.28318 + vec3(0.0, 1.5, 3.0));
    cellColor = mix(cellColor, vec3(0.6, 0.2, 0.9), 0.4);
    
    float facet = dot(normalize(-min_point), vec2(0.707)) * 0.5 + 0.5;
    vec3 finalCol = cellColor * mix(1.0, facet, uFacetDepth);
    
    vec3 edgeColor = mix(vec3(0.0, 1.0, 1.0), vec3(1.0, 0.0, 1.0), cellHash.y);
    finalCol += edgeColor * glow * (1.0 + audio * 2.0);
    
    gl_FragColor = vec4(finalCol, 1.0);
}
