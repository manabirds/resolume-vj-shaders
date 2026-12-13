/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.2831853 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "specular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] } ] }*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float hash(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = rot(1.0) * p * 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 rainbow(float t) {
    vec3 c = 0.5 + 0.5 * cos(6.2831853 * (t + vec3(0.0, 0.33, 0.67) + hueShift / 6.2831853));
    return c;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    p += tCircle * 0.4;
    
    vec2 q = p;
    q.x += fbm(p + tCircle * 0.5) * complexity;
    q.y += fbm(p - tCircle * 0.3) * complexity;
    
    float f = fbm(q);
    
    float eps = 0.01;
    float fx = (fbm(q + vec2(eps, 0.0)) - f) / eps;
    float fy = (fbm(q + vec2(0.0, eps)) - f) / eps;
    vec3 normal = normalize(vec3(-fx, -fy, 1.0));
    
    vec3 lightDir = normalize(vec3(tCircle * 0.8, 1.0));
    float ndotl = max(dot(normal, lightDir), 0.0);
    
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfDir = normalize(lightDir + viewDir);
    float spec = pow(max(dot(normal, halfDir), 0.0), 32.0) * specular;
    
    float rim = 1.0 - max(dot(normal, viewDir), 0.0);
    rim = pow(rim, 3.0);
    
    vec3 baseCol = primaryColor.rgb * f;
    vec3 refCol = rainbow(f * 2.0 + t * 0.5);
    
    vec3 col = baseCol * 0.2 + refCol * (ndotl * 0.7 + 0.3) + vec3(1.0) * spec + refCol * rim * 1.5;
    col *= (0.8 + 0.2 * audioVolume);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
