/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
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
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t)) * 0.5;
    vec2 p = uv * scale + tCircle;
    vec2 q = vec2(fbm(p + vec2(0.0, 0.0)), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + 4.0 * q + vec2(1.7, 9.2)), fbm(p + 4.0 * q + vec2(8.3, 2.8)));
    float f = fbm(p + 4.0 * r);
    float eps = 0.01;
    float fx = fbm(p + vec2(eps, 0.0) + 4.0 * r) - f;
    float fy = fbm(p + vec2(0.0, eps) + 4.0 * r) - f;
    vec3 normal = normalize(vec3(-fx * 10.0, -fy * 10.0, 1.0));
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.5));
    float diff = max(dot(normal, lightDir), 0.0);
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 16.0 * (2.0 - roughness));
    float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);
    vec3 iridColor = 0.5 + 0.5 * cos(6.2831853 * (f * iridescence + vec3(0.0, 0.33, 0.67) + hueShift));
    vec3 baseCol = primaryColor.rgb * f;
    vec3 col = baseCol * 0.2 + iridColor * diff * 0.6 + vec3(1.0) * spec * glowIntensity + iridColor * fresnel * 0.8;
    col += vec3(audioBass * 0.2);
    gl_FragColor = vec4(col, 1.0);
}
