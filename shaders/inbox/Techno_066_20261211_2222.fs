/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.1, 1.0] }, { "NAME": "metalness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 } ] }*/
mat2 rot(float a) { float s = sin(a), c = cos(a); return mat2(c, -s, s, c); }

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float box(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    p.xy *= rot(p.z * 0.1);
    vec3 q = p;
    q.z = mod(q.z, 4.0) - 2.0;
    float d1 = box(q, vec3(1.5 * scale, 1.5 * scale, 0.4));
    float d2 = box(q, vec3(1.1 * scale, 1.1 * scale, 0.6));
    return max(-d2, d1);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec3 ro = vec3(0.0, 0.0, t * 4.0);
    vec3 rd = normalize(vec3(uv, 1.0 - 0.3 * length(uv)));
    rd.xy *= rot(sin(t * 0.5) * 0.2);
    
    float d = 0.0, tCoord = 0.0;
    for(int i = 0; i < 35; i++) {
        vec3 p = ro + rd * tCoord;
        float dt = map(p);
        if(dt < 0.001 || tCoord > 15.0) break;
        tCoord += dt;
    }
    
    vec3 col = vec3(0.02);
    if(tCoord < 15.0) {
        vec3 p = ro + rd * tCoord;
        vec2 e = vec2(0.001, 0.0);
        vec3 n = normalize(vec3(map(p+e.xyy)-map(p-e.xyy), map(p+e.yxy)-map(p-e.yxy), map(p+e.yyx)-map(p-e.yyx)));
        
        vec3 lightDir = normalize(vec3(cos(t), sin(t), -1.0));
        float diff = max(dot(n, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 32.0);
        
        vec3 baseCol = primaryColor.rgb;
        baseCol = hsv2rgb(fract(rgb2hsv(baseCol) + vec3(hueShift, 0.0, 0.0)));
        
        col = baseCol * (diff * 0.7 + 0.3) + vec3(1.0) * spec * metalness;
        col *= (1.5 + beat * 0.5) * glow;
        col *= exp(-0.08 * tCoord);
    }
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
