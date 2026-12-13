/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    vec2 shift = vec2(100.0);
    mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
    for (int i = 0; i < 4; ++i) {
        v += a * noise(p);
        p = rot * p * 2.0 + shift;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t)) * 0.2;
    
    vec2 p = uv * complexity + tCircle;
    
    // Domain Warping for Liquid Chrome Flow
    vec2 q = vec2(fbm(p + vec2(0.0, 0.0)), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + 4.0 * q + vec2(1.7, 9.2)), fbm(p + 4.0 * q + vec2(8.3, 2.8)));
    float f = fbm(p + 4.0 * r);
    
    // Analytical 2.5D Surface Normal from height gradient
    float eps = 0.01;
    float fx = fbm(p + vec2(eps, 0.0)) - fbm(p - vec2(eps, 0.0));
    float fy = fbm(p + vec2(0.0, eps)) - fbm(p - vec2(0.0, eps));
    vec3 normal = normalize(vec3(-fx * 5.0, -fy * 5.0, 1.0));
    
    // Environment reflection and lighting
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    
    // Iridescent Sheen
    float sheen = sin(f * 12.0 + t + hueShift * 6.28) * 0.5 + 0.5;
    vec3 iridColor = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + sheen * 3.14 + hueShift * 6.28);
    
    vec3 col = mix(vec3(0.05, 0.05, 0.08), vec3(0.8, 0.85, 0.9), diff);
    col += iridColor * iridescence * (spec + f * 0.5);
    col += vec3(spec * 1.5);
    
    // Audio responsiveness
    col *= (1.0 + audioMed * 0.3);
    col *= glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
