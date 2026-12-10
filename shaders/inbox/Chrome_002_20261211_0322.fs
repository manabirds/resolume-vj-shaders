/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0},
    {"NAME": "roughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0},
    {"NAME": "iridescence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5}
  ]
}*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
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
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 spectrum(float n) {
    vec3 c = clamp(abs(fract(n + vec3(0.0, 0.333, 0.666)) * 6.0 - 3.0) - 1.0, 0.0, 1.0);
    return c * c * (3.0 - 2.0 * c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.x);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(sin(t), cos(t)) * 0.2;
    
    vec2 p = uv * scale + tCircle;
    p *= rot(t * 0.1);
    
    float n1 = fbm(p + vec2(t * 0.2, 0.0));
    float n2 = fbm(p - vec2(0.0, t * 0.15));
    float h = fbm(p + vec2(n1, n2));
    
    vec2 eps = vec2(0.005, 0.0);
    float hx = fbm(p + eps + vec2(n1, n2));
    float hy = fbm(p + eps.yx + vec2(n1, n2));
    vec3 normal = normalize(vec3((hx - h) / eps.x, (hy - h) / eps.x, roughness));
    
    vec3 lightDir = normalize(vec3(sin(t * 2.0), cos(t * 1.5), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 32.0);
    
    float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
    
    vec3 iridColor = spectrum(h * 3.0 + hueShift + t * 0.05);
    vec3 chrome = vec3(diff * 0.4 + 0.1) + spec * 1.2 * glowIntensity;
    vec3 col = mix(chrome, iridColor, fresnel * iridescence);
    
    col += spec * iridColor * 0.8;
    col *= smoothstep(1.5, 0.2, length(uv));
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
