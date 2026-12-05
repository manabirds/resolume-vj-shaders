/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": -3.14, "MAX": 3.14 } ] }*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    p.xy *= rot(TIME * 0.1 * speed);
    vec3 q = p;
    q.xy = mod(q.xy, 2.0 / scale) - (1.0 / scale);
    float b1 = box(q, vec3(0.3, 0.3, 0.8));
    float b2 = box(p, vec3(1.2, 1.2, 0.2));
    return min(b1, b2);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    // Safe camera: ray origin kept away from center xy
    vec3 ro = vec3(sin(lightAngle) * 4.0, cos(lightAngle) * 4.0, -3.0 - TIME * 0.5 * speed);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float t = 0.0;
    float d = 0.0;
    for(int i = 0; i < 32; i++) {
        vec3 p = ro + rd * t;
        d = map(p);
        if(d < 0.001 || t > 15.0) break;
        t += d * 0.7;
    }
    
    vec3 col = vec3(0.0);
    if(t < 15.0) {
        vec3 p = ro + rd * t;
        vec3 eps = vec3(0.01, 0.0, 0.0);
        vec3 n = normalize(vec3(
            map(p + eps.xyy) - map(p - eps.xyy),
            map(p + eps.yxy) - map(p - eps.yxy),
            map(p + eps.yyx) - map(p - eps.yyx)
        ));
        
        vec3 lightDir = normalize(vec3(1.0, 2.0, -2.0));
        float diff = max(dot(n, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 16.0);
        
        vec3 baseCol = vec3(0.1, 0.8, 1.0) * (sin(hueShift * 6.28) * 0.5 + 0.5) +
                       vec3(1.0, 0.2, 0.4) * (cos(hueShift * 6.28) * 0.5 + 0.5);
                       
        col = baseCol * (diff * 0.7 + 0.3) + vec3(1.0) * spec * glow;
        col *= max(0.0, (15.0 - t) / 15.0);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}