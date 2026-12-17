/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.05, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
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
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    
    float t = phase * 6.2831853;
    vec2 tOffset = vec2(cos(t), sin(t)) * 0.2 * speed;
    
    vec2 p = uv * uScale + tOffset;
    vec2 q = vec2(fbm(p + vec2(0.0, 0.0)), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + 4.0 * q + vec2(1.7, 9.2)), fbm(p + 4.0 * q + vec2(8.3, 2.8)));
    
    float f = fbm(p + 4.0 * r);
    f += uAudioBass * 0.2;
    
    // Analytical 2.5D Surface Normals
    float eps = 0.01;
    float fx = fbm(p + vec2(eps, 0.0) + 4.0 * r) - f;
    float fy = fbm(p + vec2(0.0, eps) + 4.0 * r) - f;
    vec3 normal = normalize(vec3(-fx * 10.0, -fy * 10.0, 1.0));
    
    vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 0.8));
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-viewDir, normal);
    
    float spec = pow(max(dot(ref, lightDir), 0.0), 16.0 / uRoughness);
    float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);
    
    vec3 iridescence = 0.5 + 0.5 * cos(6.2831853 * (f + fresnel + hueShift + vec3(0.0, 0.33, 0.67)));
    
    vec3 col = mix(vec3(0.05), iridescence, fresnel) + vec3(spec * 1.5);
    col += diff * 0.2;
    
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    gl_FragColor = vec4(col, 1.0);
}
