/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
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
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    vec2 st = uv * uScale;
    vec2 i_st = floor(st);
    vec2 f_st = fract(st);
    
    float m_dist1 = 8.0;
    float m_dist2 = 8.0;
    vec2 targetPoint;
    
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 point = hash2(i_st + neighbor);
            point = 0.5 + 0.5 * vec2(cos(t + 6.2831 * point.x), sin(t + 6.2831 * point.y));
            vec2 diff = neighbor + point - f_st;
            float dist = length(diff);
            if (dist < m_dist1) {
                m_dist2 = m_dist1;
                m_dist1 = dist;
                targetPoint = point;
            } else if (dist < m_dist2) {
                m_dist2 = dist;
            }
        }
    }
    
    float border = m_dist2 - m_dist1;
    float edgeGlow = uEdgeGlow / (border * 20.0 + 0.1);
    
    vec3 cellCol = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + targetPoint.x * 6.28 + hueShift * 6.28);
    cellCol *= (1.0 - m_dist1 * uFacetDepth * 0.5);
    
    vec3 finalCol = cellCol + vec3(0.2, 0.8, 1.0) * edgeGlow;
    gl_FragColor = vec4(finalCol, 1.0);
}
