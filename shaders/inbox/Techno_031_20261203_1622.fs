/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "gateSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": -2.0, "MAX": 2.0 } ] }*/

mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
float box(vec3 p, vec3 b) { vec3 d = abs(p) - b; return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0)); }

float map(vec3 p) {
    p.xy *= rot(TIME * 0.1);
    vec3 q = p;
    q.z = mod(p.z + TIME * speed * 2.0, 6.0) - 3.0;
    float world = 4.0 - abs(q.x) - abs(q.y);
    float gate = box(q, vec3(2.0, 2.0, 0.4));
    float mech = box(q + vec3(0.0, 0.0, sin(TIME * gateSpeed) * 1.0), vec3(1.5, 1.5, 0.2));
    float tunnel = max(-mech, gate);
    return max(world, -tunnel);
}

vec3 getNormal(vec3 p) {
    float d = map(p);
    vec2 e = vec2(0.01, 0.0);
    vec3 n = d - vec3(map(p - e.xyy), map(p - e.yxy), map(p - e.yyx));
    return normalize(n);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 ro = vec3(0.0, 0.0, -TIME * speed * 2.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    rd.xy *= rot(sin(TIME * 0.2) * 0.2);
    
    float t = 0.0;
    float d = 0.0;
    for(int i = 0; i < 64; i++) {
        p = ro + rd * t;
        d = map(p);
        if(d < 0.001 || t > 20.0) break;
        t += d * 0.7;
    }
    
    vec3 col = vec3(0.0);
    if(t < 20.0) {
        vec3 p = ro + rd * t;
        vec3 n = getNormal(p);
        float occ = 1.0 - (t / 20.0);
        vec3 baseCol = hsv2rgb(vec3(hueShift + p.z * 0.05, 0.8, 0.9));
        col = baseCol * (dot(n, normalize(vec3(1.0, 2.0, -1.0))) * 0.5 + 0.5) * occ;
        col += pow(max(0.0, 1.0 - abs(d)), 4.0) * baseCol * glowIntensity;
    }
    
    col += vec3(0.05, 0.1, 0.2) * (1.0 - (t / 20.0));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}