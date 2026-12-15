/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float ang = loopT * 6.2831853;
    vec2 tCirc = vec2(cos(ang), sin(ang)) * 0.5;
    
    vec2 st = uv * facetScale;
    vec2 i_st = floor(st);
    vec2 f_st = fract(st);
    
    float m_dist = 1.0;
    vec2 m_point = vec2(0.0);
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 p = hash2(i_st + neighbor);
            p = 0.5 + 0.5 * sin(ang + 6.2831 * p);
            vec2 diff = neighbor + p - f_st;
            float dist = length(diff);
            if (dist < m_dist) {
                m_dist = dist;
                m_point = p;
            }
        }
    }
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 3; i++) {
        float shift = float(i) * 0.05 * dispersion;
        float c = fract(m_dist * 3.0 + shift + m_point.x);
        col[i] = smoothstep(0.0, 0.8, c);
    }
    
    float spec = pow(clamp(1.0 - m_dist, 0.0, 1.0), 8.0) * (1.0 + audioHigh * 2.0);
    col += vec3(spec);
    col *= vec3(0.8, 0.9, 1.0);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
