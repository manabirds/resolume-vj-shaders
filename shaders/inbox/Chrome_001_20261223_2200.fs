/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Futuristic Y2K Liquid Chrome Background", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "warpDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 }, { "NAME": "specular", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec2 hash(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return -1.0 + 2.0 * fract(sin(p) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(dot(hash(i + vec2(0.0, 0.0)), f - vec2(0.0, 0.0)),
                   dot(hash(i + vec2(1.0, 0.0)), f - vec2(1.0, 0.0)), u.x),
               mix(dot(hash(i + vec2(0.0, 1.0)), f - vec2(0.0, 1.0)),
                   dot(hash(i + vec2(1.0, 1.0)), f - vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = p * 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    vec2 q = vec2(fbm(p + tCircle * 0.5), fbm(p - tCircle * 0.5));
    vec2 r = vec2(fbm(p + warpDepth * q + tCircle), fbm(p - warpDepth * q - tCircle));
    
    float f = fbm(p + r);
    
    vec3 col = vec3(0.1, 0.15, 0.2) + vec3(0.8, 0.85, 0.9) * f;
    vec2 eps = vec2(0.01, 0.0);
    float fx = fbm(p + r + eps) - fbm(p + r - eps);
    float fy = fbm(p + r + eps.yx) - fbm(p + r - eps.yx);
    vec3 normal = normalize(vec3(-fx, -fy, 0.2));
    
    vec3 lightDir = normalize(vec3(tCircle, 1.0));
    float ndl = max(dot(normal, lightDir), 0.0);
    float spec = pow(ndl, 16.0) * specular;
    
    vec3 iridescence = 0.5 + 0.5 * cos(6.2831 * (f + vec3(0.0, 0.33, 0.67)));
    vec3 finalCol = mix(col * iridescence, vec3(1.0), spec);
    
    gl_FragColor = vec4(finalCol, 1.0);
}
