/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Y2K Liquid Chrome and mercury slime VJ main visual loop.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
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
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * uSpeed, 8.0) / 8.0;
    float phase = tLoop * 6.2831853;
    vec2 p = uv * uScale + vec2(cos(phase), sin(phase)) * 0.2;
    float h = fbm(p);
    float eps = 0.01;
    float hx = fbm(p + vec2(eps, 0.0)) - fbm(p - vec2(eps, 0.0));
    float hy = fbm(p + vec2(0.0, eps)) - fbm(p - vec2(0.0, eps));
    vec3 normal = normalize(vec3(-hx * 5.0, -hy * 5.0, 1.0));
    vec3 lightDir = normalize(vec3(cos(phase), sin(phase), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
    vec3 envColor = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + h * 6.2831853 + uHueShift * 6.2831853);
    vec3 col = envColor * (diff * 0.5 + 0.5) + vec3(1.0) * spec * uMetallic;
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
