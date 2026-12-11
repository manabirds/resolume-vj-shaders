/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] } ] }*/
vec2 hash22(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(vec2(p.x * p.y, (p.x + p.y) * p.x));
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec2 st = uv * facetScale;
    vec2 ip = floor(st);
    vec2 fp = fract(st);
    
    float m = 8.0;
    vec2 mp = vec2(0.0);
    for (int y= -1; y <= 1; y++) {
        for (int x= -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x),float(y));
            vec2 point = hash22(ip + neighbor);
            point = 0.5 + 0.5 * sin(t + 6.2831 * point);
            vec2 diff = neighbor + point - fp;
            float dist = length(diff);
            if(dist < m) {
                m = dist;
                mp = point;
            }
        }
    }
    
    float facet = smoothstep(0.0, 0.8, m);
    float caustic = pow(1.0 - m, 3.0);
    
    vec3 baseColor = gemColor.rgb;
    baseColor = hsv2rgb(fract(rgb2hsv(baseColor) + vec3(hueShift + mp.x * 0.2, 0.0, 0.0)));
    
    vec3 col = baseColor * caustic * (1.5 + beat * 0.8);
    col += vec3(1.0, 0.9, 1.0) * pow(facet, 4.0) * 0.8;
    
    col *= glow * smoothstep(1.2, 0.2, length(uv));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
