/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }, { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.7, 0.8, 0.9, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
    vec3 q = p;
    q.z = mod(p.z + t * 2.0, 8.0) - 4.0;
    float d1 = boxSDF(q, vec3(1.8, 1.8, 0.4));
    vec3 q2 = q;
    q2.xy = abs(q2.xy) - vec2(1.2, 1.2);
    float d2 = boxSDF(q2, vec3(0.3, 0.3, 0.8));
    return max(-d1 + 0.1, d2);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float depth = 0.0;
    float d = 0.0;
    for(int i = 0; i < 32; i++) {
        vec3 p = ro + rd * depth;
        d = map(p, t);
        if(d < 0.005 || depth > 12.0) break;
        depth += d;
    }
    
    vec3 col = vec3(0.02, 0.02, 0.03);
    if(depth < 12.0) {
        vec3 p = ro + rd * depth;
        vec3 e = vec3(0.01, 0.0, 0.0);
        vec3 n = normalize(vec3(
            map(p + e.xyy, t) - map(p - e.xyy, t),
            map(p + e.yxy, t) - map(p - e.yxy, t),
            map(p + e.yyx, t) - map(p - e.yyx, t)
        ));
        vec3 lightDir = normalize(vec3(sin(t), cos(t), -1.0));
        float diff = max(dot(n, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 32.0) * specularGlow;
        
        vec3 baseM = metalColor.rgb;
        col = baseM * (diff * 0.7 + 0.3) + vec3(1.0) * spec;
        col += laserColor.rgb * (1.0 - smoothstep(0.0, 0.5, depth)) * 0.5;
    }
    
    float audioBoost = 1.0 + audioBass * 0.4;
    col *= audioBoost;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
