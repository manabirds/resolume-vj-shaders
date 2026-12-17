/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "metalness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
    p.xy *= rot(t * 0.2);
    vec3 q = p;
    q.xy = mod(q.xy + 2.0, 4.0) - 2.0;
    float b1 = box(q, vec3(0.8, 0.8, 4.0));
    float c1 = length(p.xy) - 1.2;
    return max(-c1, b1);
}

vec3 getNormal(vec3 p, float t) {
    float e = 0.001;
    vec3 n = vec3(
        map(p + vec3(e, 0, 0), t) - map(p - vec3(e, 0, 0), t),
        map(p + vec3(0, e, 0), t) - map(p - vec3(0, e, 0), t),
        map(p + vec3(0, 0, e), t) - map(p - vec3(0, 0, e), t)
    );
    return normalize(n);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    if (length(uv) < 0.35) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv * scale, 1.0));
    
    float d = 0.0;
    float tDist = 0.0;
    for (int i = 0; i < 32; i++) {
        vec3 p = ro + rd * tDist;
        d = map(p, t);
        if (abs(d) < 0.001 || tDist > 10.0) break;
        tDist += d;
    }
    
    vec3 col = vec3(0.0);
    if (tDist < 10.0) {
        vec3 p = ro + rd * tDist;
        vec3 n = getNormal(p, t);
        vec3 lightPos = vec3(2.0 * sin(t), 2.0 * cos(t), -1.0);
        vec3 l = normalize(lightPos - p);
        
        float diff = max(dot(n, l), 0.0);
        vec3 h = normalize(l - rd);
        float spec = pow(max(dot(n, h), 0.0), 32.0) * metalness;
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        
        vec3 baseCol = primaryColor.rgb;
        col = baseCol * (diff * 0.5 + 0.1) + vec3(1.0) * spec + baseCol * rim * 1.5;
        col *= glow;
        col += vec3(1.0, 0.1, 0.2) * (1.0 - smoothstep(0.0, 0.5, abs(length(p.xy) - 1.2))) * 0.8;
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
